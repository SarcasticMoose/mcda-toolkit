import type { LoadContext, Plugin } from '@docusaurus/types';
import type { LoadedContent } from '@docusaurus/plugin-content-docs';

/**
 * Collects every doc page whose front matter declares a NuGet package, so the
 * installation page can list extension packages without a hardcoded list.
 *
 * Add to a doc page:
 *   ---
 *   package: McdaToolkit.Extensions.Algorithms.Vikor
 *   package_description: The VIKOR method.
 *   ---
 *
 * Read on the client with usePluginData('extension-packages') (see
 * src/components/ExtensionPackages). Runs at build time, after all docs are loaded.
 */
export type ExtensionPackage = {
  id: string;
  description: string;
  permalink: string;
};

export default function extensionPackagesPlugin(_context: LoadContext): Plugin {
  return {
    name: 'extension-packages',
    async allContentLoaded({ allContent, actions }) {
      const docs = allContent['docusaurus-plugin-content-docs']?.default as LoadedContent | undefined;
      const current = docs?.loadedVersions.find((v) => v.versionName === 'current') ?? docs?.loadedVersions[0];

      const packages: ExtensionPackage[] = (current?.docs ?? [])
        .filter((doc) => typeof doc.frontMatter.package === 'string' && !doc.unlisted)
        .map((doc) => ({
          id: doc.frontMatter.package as string,
          description: String(doc.frontMatter.package_description ?? ''),
          permalink: doc.permalink,
        }))
        .sort((a, b) => a.id.localeCompare(b.id));

      actions.setGlobalData({ packages });
    },
  };
}
