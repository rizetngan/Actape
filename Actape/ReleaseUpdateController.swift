import AppKit
import SwiftUI
import Combine

@MainActor
final class ReleaseUpdateController: ObservableObject {
    private var started = false
    @Published private var checking = false
    private var notified = ""
    private struct Asset: Decodable { let name: String }
    private struct Release: Decodable { let tag_name: String; let draft: Bool; let prerelease: Bool; let assets: [Asset] }

    func start(isIdle: @escaping @MainActor () -> Bool) async {
        guard !started else { return }
        started = true
        try? await Task.sleep(nanoseconds: 10_000_000_000)
        while !Task.isCancelled {
            await check(manual: false, isIdle: isIdle)
            try? await Task.sleep(nanoseconds: 21_600_000_000_000)
        }
        started = false
    }

    func check(manual: Bool, isIdle: @escaping @MainActor () -> Bool) async {
        guard !checking else { return }
        checking = true
        defer { checking = false }
        var confirmed = false
        do {
            var request = URLRequest(url: URL(string: "https://api.github.com/repos/rizetngan/Actape/releases/latest")!)
            request.timeoutInterval = 15
            request.setValue("Actape-Updater", forHTTPHeaderField: "User-Agent")
            let (data, response) = try await URLSession.shared.data(for: request)
            guard (response as? HTTPURLResponse)?.statusCode == 200 else { throw URLError(.badServerResponse) }
            let release = try JSONDecoder().decode(Release.self, from: data)
            let tag = release.tag_name
            let current = Bundle.main.object(forInfoDictionaryKey: "CFBundleShortVersionString") as? String ?? ""
            guard !release.draft, !release.prerelease, tag.range(of: "^v[0-9]+\\.[0-9]+\\.[0-9]+$", options: .regularExpression) != nil,
                  String(tag.dropFirst()).compare(current, options: .numeric) == .orderedDescending else {
                if manual { show("No newer stable release.") }; return
            }
            guard release.assets.contains(where: { $0.name == "Actape-macOS-\(tag)-universal.zip" }),
                  release.assets.contains(where: { $0.name == "SHA256SUMS.txt" }) else { throw URLError(.cannotDecodeContentData) }
            guard isIdle() else { if manual { show("Finish recording or playback before updating.") }; return }
            guard manual || notified != tag else { return }
            notified = tag
            let alert = NSAlert()
            alert.messageText = "Actape \(tag) is available"
            alert.informativeText = "Install the verified release and restart Actape. Your macros will be preserved."
            alert.addButton(withTitle: "Update")
            alert.addButton(withTitle: "Later")
            guard alert.runModal() == .alertFirstButtonReturn else { return }
            confirmed = true
            let installed = Bundle.main.bundleURL.path
            let allowed = ["/Applications/Actape.app", NSHomeDirectory()+"/Applications/Actape.app"]
            guard allowed.contains(installed), FileManager.default.isWritableFile(atPath: (installed as NSString).deletingLastPathComponent),
                  let bundled = Bundle.main.url(forResource: "ActapeUpdateInstaller", withExtension: "txt") else {
                NSWorkspace.shared.open(URL(string: "https://github.com/rizetngan/Actape/releases/tag/"+tag)!)
                return
            }
            let directory = FileManager.default.temporaryDirectory.appendingPathComponent(UUID().uuidString)
            try FileManager.default.createDirectory(at: directory, withIntermediateDirectories: true)
            let helper = directory.appendingPathComponent("install.sh")
            try FileManager.default.copyItem(at: bundled, to: helper)
            let log = directory.appendingPathComponent("update.log")
            FileManager.default.createFile(atPath: log.path, contents: nil)
            let handle = try FileHandle(forWritingTo: log)
            let process = Process()
            process.executableURL = URL(fileURLWithPath: "/bin/bash")
            process.arguments = ["-c", "if /bin/bash \"$1\" --version \"$2\" \"$3\" \"$4\"; then :; else /usr/bin/osascript -e 'display alert \"Actape update failed\" message \"See the updater log in the temporary directory.\"'; /usr/bin/open -a Actape; fi", "actape-updater", helper.path, tag, String(ProcessInfo.processInfo.processIdentifier), installed]
            process.standardOutput = handle
            process.standardError = handle
            guard isIdle() else { return }
            try process.run()
            NSApp.terminate(nil)
        } catch { if manual || confirmed { show("Update failed: "+error.localizedDescription) } }
    }
    private func show(_ message: String) {
        let alert = NSAlert(); alert.messageText = message; alert.runModal()
    }
}
