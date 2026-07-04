#!/bin/zsh
# Launch TeddyBench (Avalonia GUI) on macOS.
# Requires: brew install dotnet@8 ffmpeg
# Optional: VLC.app in /Applications for in-app audio playback on Apple Silicon.

set -e
cd "$(dirname "$0")"

export DOTNET_ROOT="${DOTNET_ROOT:-/opt/homebrew/opt/dotnet@8/libexec}"
export PATH="/opt/homebrew/opt/dotnet@8/bin:/opt/homebrew/bin:$PATH"

exec dotnet run --project TeddyBench.Avalonia -c Release "$@"
