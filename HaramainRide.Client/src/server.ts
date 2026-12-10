import { createReadStream, existsSync, statSync } from 'node:fs';
import { createServer } from 'node:http';
import { extname, join, normalize } from 'node:path';
import { AngularNodeAppEngine } from '@angular/ssr/node';

const browserDist = join(import.meta.dirname, '../browser');
const engine = new AngularNodeAppEngine();
const port = Number(process.env['PORT'] ?? 4000);

const server = createServer(async (req, res) => {
  const request = new Request(new URL(req.url ?? '/', `http://${req.headers.host ?? 'localhost'}`), { method: req.method });
  const response = await engine.handle(request);
  if (response) {
    res.statusCode = response.status;
    response.headers.forEach((value, key) => res.setHeader(key, value));
    res.end(Buffer.from(await response.arrayBuffer()));
    return;
  }
  const pathname = normalize(new URL(req.url ?? '/', 'http://localhost').pathname).replace(/^\(\.\.[/\\])+/, '');
  const file = join(browserDist, pathname);
  if (existsSync(file) && statSync(file).isFile()) {
    res.statusCode = 200;
    createReadStream(file).pipe(res);
    return;
  }
  res.statusCode = 404;
  res.end('Not found');
});

server.listen(port, () => {
  console.log(`Haramain Ride client listening on ${port}`);
});
