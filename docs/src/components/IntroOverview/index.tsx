import type { ReactNode } from 'react';
import clsx from 'clsx';
import Link from '@docusaurus/Link';
import { useDocsVersion } from '@docusaurus/plugin-content-docs/client';
import styles from './styles.module.css';

/* ─────────────────────────────────────────────
   Architecture: one line from data to result,
   with the NuGet package behind each stop
──────────────────────────────────────────── */

type Stop = {
  title: string;
  api: string;
  note: ReactNode;
  core?: boolean;
  highlight?: boolean;
};

const stops: Stop[] = [
  { title: 'Data', api: 'matrix + criteria', note: <>in code; file importers planned</> },
  { title: 'Problem', api: '.ApplyCrispData(…)', note: 'alternatives, criteria, weights', core: true },
  { title: 'Steps', api: '.ApplyNormalizationStep(…)', note: 'run in the order added', core: true },
  { title: 'Validate', api: '.Build()', note: 'bad input gives a failed Result', core: true },
  { title: 'Method', api: '.Execute(method)', note: null, highlight: true },
  { title: 'Result', api: '.Solution', note: <>scores per alternative; exporters planned</> },
];

// Method extensions are read from the docs: every page under
// docs/extensions/algorithms/ (except the overview) shows up here,
// so a new method appears in the diagram as soon as its page exists.
const METHOD_DOCS = 'extensions/algorithms/';

function useMethodDocs() {
  const { docs } = useDocsVersion();
  return Object.values(docs)
    .filter((doc) => doc.id.startsWith(METHOD_DOCS) && !/overview|overwiew/i.test(doc.id))
    .map((doc) => ({ id: doc.id, name: doc.title.split(' (')[0] }))
    .sort((a, b) => a.name.localeCompare(b.name));
}

function MethodList() {
  const methods = useMethodDocs();
  return (
    <span className={styles.methodList}>
      {methods.map((m) => (
        <Link key={m.id} to={`/docs/${m.id}`} className={styles.methodChip}>
          {m.name}
        </Link>
      ))}
      <span className={clsx(styles.methodChip, styles.methodNext)}>+ next</span>
    </span>
  );
}

export function ArchitectureMap(): ReactNode {
  return (
    <figure className={styles.map}>
      <div className={styles.groups} aria-hidden>
        <span className={styles.groupCore}>McdaToolkit</span>
        <span className={styles.groupExt}>extension package</span>
      </div>
      <div className={styles.track}>
        <span className={styles.rail} aria-hidden>
          <span className={styles.light} />
        </span>
        <ol className={styles.stops}>
          {stops.map((s) => (
            <li key={s.title} className={clsx(styles.stop, s.core && styles.stopCore, s.highlight && styles.stopMethod)}>
              <span className={styles.dot} aria-hidden />
              <span className={styles.stopTitle}>
                {s.title}
                {s.core && <span className={styles.mobileTag}>McdaToolkit</span>}
                {s.highlight && <span className={styles.mobileTag}>extension</span>}
              </span>
              <code className={styles.stopApi}>{s.api}</code>
              <span className={styles.stopNote}>{s.highlight ? <MethodList /> : s.note}</span>
            </li>
          ))}
        </ol>
      </div>
    </figure>
  );
}
