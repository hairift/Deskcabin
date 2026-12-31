// swift-tools-version: 6.2
import Foundation
import PackageDescription

// The package lives in mac/; the Rust core is beside it in core/.
let repositoryRoot = URL(fileURLWithPath: #filePath).deletingLastPathComponent().deletingLastPathComponent().path
let rustCoreLibrary = "\(repositoryRoot)/core/target/release/libdeskcabin_core.a"
// Release builds optimize for size; build.sh retries with -O if a compiler crashes on that.
let releaseOptimization = ProcessInfo.processInfo.environment["DESKCABIN_SWIFT_OPTIMIZE"] ?? "-Osize"
// Swift 6.2.4 emits incomplete DWARF 5 name indexes (including KeyPath entries),
// which fail dsymutil's input verification. DWARF 4 keeps full, valid debug info.
let debugInfoSettings: [SwiftSetting] = [
    .unsafeFlags(["-dwarf-version=4"], .when(platforms: [.macOS])),
]

let package = Package(
    name: "Deskcabin",
    platforms: [.macOS(.v15)],
    targets: [
        .target(
            name: "DeskcabinCoreFFI",
            linkerSettings: [
                // Use the static archive, not the adjacent dylib. Its Rust implementation
                // symbols are private to this image; XCTest bundles must not export them.
                // Otherwise unused rusqlite APIs retain references to newer SQLite symbols.
                .unsafeFlags(["-Xlinker", "-load_hidden", "-Xlinker", rustCoreLibrary,
                              "-Xlinker", "-dead_strip"], .when(platforms: [.macOS])),
                .linkedLibrary("iconv"),
                // The core uses the system's SQLite (see core/Cargo.toml).
                .linkedLibrary("sqlite3"),
                // Connector secrets go to the Keychain (keyring, see core/Cargo.toml).
                .linkedFramework("Security"),
                .linkedFramework("CoreFoundation"),
            ]
        ),
        .target(
            name: "DeskcabinCore",
            dependencies: ["DeskcabinCoreFFI"],
            swiftSettings: [.swiftLanguageMode(.v5)]
        ),
        .executableTarget(
            name: "Deskcabin",
            dependencies: ["DeskcabinCore"],
            swiftSettings: [
                .defaultIsolation(MainActor.self),
                // Smaller code; SwiftUI does the heavy drawing, so the app's own code isn't hot.
                .unsafeFlags([releaseOptimization], .when(configuration: .release)),
            ]
        ),
        .testTarget(name: "DeskcabinTests", dependencies: ["Deskcabin"]),
        .testTarget(name: "DebugSymbolsTests", dependencies: ["Deskcabin"]),
    ]
)

// Apply after declaring targets so new test targets cannot silently retain DWARF 5.
for target in package.targets where [.regular, .executable, .test].contains(target.type) {
    target.swiftSettings = (target.swiftSettings ?? []) + debugInfoSettings
}
