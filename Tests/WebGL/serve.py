"""Serve the local Unity release with Brotli headers for the browser tests."""
from functools import partial
from http.server import SimpleHTTPRequestHandler, ThreadingHTTPServer
from pathlib import Path


class GameFiles(SimpleHTTPRequestHandler):
    def guess_type(self, path):
        return super().guess_type(path.removesuffix(".br"))

    def end_headers(self):
        if self.path.partition("?")[0].endswith(".br"):
            self.send_header("Content-Encoding", "br")
        super().end_headers()


if __name__ == "__main__":
    root = Path(__file__).resolve().parents[2] / "Builds" / "CrazyGamesRelease"
    if not (root / "index.html").is_file():
        raise SystemExit("Build the CrazyGames desktop release first.")
    handler = partial(GameFiles, directory=str(root))
    with ThreadingHTTPServer(("127.0.0.1", 18286), handler) as server:
        server.serve_forever()
