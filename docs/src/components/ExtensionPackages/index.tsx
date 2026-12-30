import type { ReactNode } from 'react';
import Link from '@docusaurus/Link';
import { usePluginData } from '@docusaurus/useGlobalData';
import type { ExtensionPackage } from '@site/plugins/extensionPackages';
import styles from './styles.module.css';

/**
 * Package list for the installation page. McdaToolkit is fixed; the method rows
 * come from docs with a `package` front matter key (collected by
 * plugins/extensionPackages.ts at build time), so a new extension page shows up
 * here on the next build.
 */
export default function ExtensionPackages({ methodsOnly = false }: { methodsOnly?: boolean }): ReactNode {
  const { packages } = usePluginData('extension-packages') as { packages: ExtensionPackage[] };

  return (
    <ul className={styles.list}>
      {!methodsOnly && (
        <li className={styles.row}>
          <code className={styles.id}>McdaToolkit</code>
          <span className={styles.desc}>The pipeline, input validation and normalization. Always needed.</span>
        </li>
      )}
      {packages.map((p) => (
        <li key={p.id} className={styles.row}>
          <Link to={p.permalink} className={styles.idLink}>
            <code className={styles.id}>{p.id}</code>
          </Link>
          <span className={styles.desc}>{p.description}</span>
        </li>
      ))}
    </ul>
  );
}
