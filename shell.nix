let
  pkgs = import <nixpkgs> { };
in

pkgs.mkShell {
  nativeBuildInputs = with pkgs; [
    roslyn-ls
    dotnet-sdk_10

    rust-analyzer
    cargo
    rustc
    rustfmt
    clippy
  ];
}
