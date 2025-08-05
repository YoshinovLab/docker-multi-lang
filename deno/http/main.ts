function handler(_req: Request) {
  return new Response("Hello, World from Deno HTTP Server!", {
    headers: { "content-type": "text/plain" },
  });
}

Deno.serve(handler);
