import AppKit

enum ClipboardError: Error {
    case changed
    case writeFailed
}

func appendFiles(_ paths: [String], to pasteboard: NSPasteboard) throws {
    guard !paths.isEmpty else { return }
    let changeCount = pasteboard.changeCount
    let existing = pasteboard.readObjects(
        forClasses: [NSURL.self],
        options: [.urlReadingFileURLsOnly: true]
    ) as? [URL] ?? []
    let selected = paths.map { URL(fileURLWithPath: $0) }

    // Keep the original order and copy each source path only once.
    var seen = Set<String>()
    let files = (existing + selected).map { ($0 as NSURL).filePathURL ?? $0 }.filter {
        seen.insert($0.path).inserted
    }
    guard pasteboard.changeCount == changeCount else { throw ClipboardError.changed }
    pasteboard.clearContents()
    guard pasteboard.writeObjects(files.map { $0 as NSURL }) else {
        throw ClipboardError.writeFailed
    }
}

do {
    try appendFiles(Array(CommandLine.arguments.dropFirst()), to: .general)
    // Give the pasteboard server time to retain the file representations before this process exits.
    RunLoop.current.run(until: Date(timeIntervalSinceNow: 0.15))
} catch {
    exit(EXIT_FAILURE)
}
