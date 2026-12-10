import { RenderMode, ServerRoute } from '@angular/ssr';
import { indexedPaths, languages } from './core/seo/catalog';

const langs = languages.map((lang) => lang.code);
const vehicleSlugs = ['hyundai-staria', 'hyundai-h1', 'toyota-hiace', 'toyota-camry'];

export const serverRoutes: ServerRoute[] = [
  { path: 'login', renderMode: RenderMode.Client },
  { path: 'register', renderMode: RenderMode.Client },
  { path: 'account', renderMode: RenderMode.Client },
  { path: 'admin', renderMode: RenderMode.Client },
  { path: 'admin/seo', renderMode: RenderMode.Client },
  { path: ':lang/book', renderMode: RenderMode.Prerender, getPrerenderParams: async () => langs.map((lang) => ({ lang })) },
  { path: ':lang/confirmation/:ref', renderMode: RenderMode.Client },
  { path: ':lang/guides/:slug', renderMode: RenderMode.Client },
  { path: ':lang/vehicles', renderMode: RenderMode.Prerender, getPrerenderParams: async () => langs.map((lang) => ({ lang })) },
  {
    path: ':lang/vehicles/:slug',
    renderMode: RenderMode.Prerender,
    getPrerenderParams: async () => langs.flatMap((lang) => vehicleSlugs.map((slug) => ({ lang, slug }))),
  },
  { path: ':lang/guides', renderMode: RenderMode.Prerender, getPrerenderParams: async () => langs.map((lang) => ({ lang })) },
  { path: ':lang', renderMode: RenderMode.Prerender, getPrerenderParams: async () => langs.map((lang) => ({ lang })) },
  {
    path: ':lang/:page',
    renderMode: RenderMode.Prerender,
    getPrerenderParams: async () =>
      indexedPaths()
        .map((path) => path.split('/').filter(Boolean))
        .filter((parts) => parts.length === 2 && parts[1] !== 'vehicles' && parts[1] !== 'guides')
        .map(([lang, page]) => ({ lang, page })),
  },
  { path: '**', renderMode: RenderMode.Client },
];
