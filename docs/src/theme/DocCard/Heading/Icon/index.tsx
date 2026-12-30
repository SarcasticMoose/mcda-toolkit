import type { ReactNode } from 'react';
import clsx from 'clsx';
import { ThemeClassNames } from '@docusaurus/theme-common';
import isInternalUrl from '@docusaurus/isInternalUrl';
import type { Props } from '@theme/DocCard/Heading/Icon';
import styles from './styles.module.css';

// Docusaurus falls back to these emoji when a sidebar label has none of its own.
// We swap them for line icons that match the site; an emoji written into a label is kept.
const FALLBACK_EMOJI = new Set(['🗃', '🗃️', '📄', '📄️', '🔗']);

const CategoryIcon = () => (
  <svg viewBox="0 0 24 24" width="18" height="18" fill="none" stroke="currentColor" strokeWidth="1.7" strokeLinecap="round" strokeLinejoin="round" aria-hidden>
    <path d="M12 3 3 7.5l9 4.5 9-4.5L12 3Z" />
    <path d="m3 12 9 4.5 9-4.5" />
    <path d="m3 16.5 9 4.5 9-4.5" />
  </svg>
);

const DocIcon = () => (
  <svg viewBox="0 0 24 24" width="18" height="18" fill="none" stroke="currentColor" strokeWidth="1.7" strokeLinecap="round" strokeLinejoin="round" aria-hidden>
    <path d="M14 3H7a2 2 0 0 0-2 2v14a2 2 0 0 0 2 2h10a2 2 0 0 0 2-2V8l-5-5Z" />
    <path d="M14 3v5h5" />
    <path d="M9 13h6M9 17h4" />
  </svg>
);

const ExternalIcon = () => (
  <svg viewBox="0 0 24 24" width="18" height="18" fill="none" stroke="currentColor" strokeWidth="1.7" strokeLinecap="round" strokeLinejoin="round" aria-hidden>
    <path d="M7 17 17 7" />
    <path d="M8 7h9v9" />
  </svg>
);

export default function DocCardHeadingIcon({ item, icon }: Props): ReactNode {
  const isFallback = typeof icon === 'string' && FALLBACK_EMOJI.has(icon.trim());

  let content: ReactNode = icon;
  let variant: string | undefined;
  if (isFallback) {
    if (item.type === 'category') {
      content = <CategoryIcon />;
      variant = styles.category;
    } else if ('href' in item && item.href && !isInternalUrl(item.href)) {
      content = <ExternalIcon />;
      variant = styles.external;
    } else {
      content = <DocIcon />;
    }
  }

  return (
    <span className={clsx(ThemeClassNames.docs.docCard.icon, styles.icon, isFallback && styles.svg, variant)}>
      {content}
    </span>
  );
}
