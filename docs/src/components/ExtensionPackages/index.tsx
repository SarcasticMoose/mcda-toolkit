import type { ReactNode } from 'react';
import Link from '@docusaurus/Link';
import { usePluginData } from '@docusaurus/useGlobalData';
import type { ExtensionPackage } from '@site/plugins/extensionPackages';
import styles from './styles.module.css';

type Bundle = {
  id: string;
  description: string;
  /** Library DLLs packed into the bundle; they are not published on their own. */
  contains: string[];
  /** Bundle this one depends on, if any. */
  dependsOn?: string;
};

/** Bundle packages, mirroring the projects under pack/. */
const BUNDLES: Bundle[] = [
  {
    id: 'McdaToolkit',
    description: 'The pipeline, input validation and normalization. Always needed.',
    contains: ['Core', 'Normalization', 'Validation', 'Pipeline'],
  },
  {
    id: 'McdaToolkit.Fuzzy',
    description: 'Fuzzy numbers and the fuzzy pipeline. Comes with every fuzzy method.',
    contains: ['Fuzzy'],
    dependsOn: 'McdaToolkit',
  },
];

/** The bundles a package brings in, nearest first: McdaToolkit.Fuzzy → McdaToolkit. */
function chain(bundleId: string | undefined): string[] {
  const ids: string[] = [];
  for (let id = bundleId; id; id = BUNDLES.find((b) => b.id === id)?.dependsOn) {
    ids.push(id);
  }
  return ids;
}

function BringsIn({ bundle }: { bundle: string | undefined }): ReactNode {
  const ids = chain(bundle);
  if (ids.length === 0) return null;
  return (
    <span className={styles.metaGroup}>
      <span className={styles.metaLabel}>brings in</span>
      {ids.map((id, i) => (
        <span key={id} className={styles.metaGroup}>
          {i > 0 && <span className={styles.arrow} aria-hidden="true">→</span>}
          <span className={styles.chip}>{id}</span>
        </span>
      ))}
    </span>
  );
}

/**
 * Package list for the installation page. The bundle rows (McdaToolkit, McdaToolkit.Fuzzy) are fixed;
 * the method rows come from docs with a `package` front matter key (collected by
 * plugins/extensionPackages.ts at build time), so a new extension page shows up
 * here on the next build. Every row shows which bundles the package brings in.
 * `bundle` keeps only the methods built on that bundle, e.g. McdaToolkit.Fuzzy for the fuzzy methods.
 */
export default function ExtensionPackages({
  methodsOnly = false,
  bundle,
}: {
  methodsOnly?: boolean;
  bundle?: string;
}): ReactNode {
  const { packages: all } = usePluginData('extension-packages') as { packages: ExtensionPackage[] };
  const packages = bundle ? all.filter((p) => p.bundle === bundle) : all;

  return (
    <ul className={styles.list}>
      {!methodsOnly && BUNDLES.map((b) => (
        <li key={b.id} className={styles.row}>
          <span className={styles.idCell}>
            <code className={styles.id}>{b.id}</code>
            <span className={styles.bundleTag} title="Packs several library DLLs into one package">bundle</span>
          </span>
          <span className={styles.descCell}>
            <span className={styles.desc}>{b.description}</span>
            <span className={styles.meta}>
              <span className={styles.metaGroup}>
                <span className={styles.metaLabel}>contains</span>
                {b.contains.map((c) => (
                  <span key={c} className={`${styles.chip} ${styles.chipInner}`}>{c}</span>
                ))}
              </span>
              <BringsIn bundle={b.dependsOn} />
            </span>
          </span>
        </li>
      ))}
      {packages.map((p) => (
        <li key={p.id} className={styles.row}>
          <span className={styles.idCell}>
            <Link to={p.permalink} className={styles.idLink}>
              <code className={styles.id}>{p.id}</code>
            </Link>
          </span>
          <span className={styles.descCell}>
            <span className={styles.desc}>{p.description}</span>
            <span className={styles.meta}>
              <BringsIn bundle={p.bundle} />
            </span>
          </span>
        </li>
      ))}
    </ul>
  );
}
