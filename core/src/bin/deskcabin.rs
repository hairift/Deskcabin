//! `deskcabin`: read and change Deskcabin work items from a shell or an agent. Run `deskcabin help`.
//! The app ships the same command inside its own executable; see `cli.rs`.

use std::process::ExitCode;

fn main() -> ExitCode {
    let status = deskcabin_core::cli::run(std::env::args().skip(1).collect());
    ExitCode::from(u8::try_from(status).unwrap_or(1))
}
