import type { ReactNode } from 'react';
import clsx from 'clsx';
import styles from './styles.module.css';

/* ─────────────────────────────────────────────
   How the TOPSIS result of the first ranking maps
   back to the input rows (values from a real run)
──────────────────────────────────────────── */

const rows = [
  { name: 'Laptop A', score: 0.259 },
  { name: 'Laptop B', score: 0.589 },
  { name: 'Laptop C', score: 0.647 },
];

const bestIndex = 3; // 1-based, as returned by BestAlternativeIndex

export function ResultReadout(): ReactNode {
  return (
    <figure className={styles.readout}>
      <ol className={styles.rows}>
        {rows.map((r, i) => {
          const best = i + 1 === bestIndex;
          return (
            <li key={r.name} className={clsx(styles.row, best && styles.best)}>
              <span className={styles.idx}>{i + 1}</span>
              <span className={styles.name}>{r.name}</span>
              <span className={styles.bar} aria-hidden>
                <span style={{ width: `${r.score * 100}%` }} />
              </span>
              <span className={styles.score}>{r.score.toFixed(3)}</span>
              {best && <code className={styles.tag}>BestAlternativeIndex = {bestIndex}</code>}
            </li>
          );
        })}
      </ol>
      <figcaption className={styles.caption}>
        <code>Alternatives</code> comes back in the same order as the matrix rows. The index is 1-based, so
        subtract 1 before using it on an array.
      </figcaption>
    </figure>
  );
}
