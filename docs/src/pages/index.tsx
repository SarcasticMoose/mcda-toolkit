import { useState, type ReactNode } from 'react';
import clsx from 'clsx';
import Link from '@docusaurus/Link';
import useDocusaurusContext from '@docusaurus/useDocusaurusContext';
import Layout from '@theme/Layout';
import CodeBlock from '@theme/CodeBlock';
import Heading from '@theme/Heading';
import { useNugetVersion } from '@site/src/hooks/useNugetVersion';
import { useNugetDownloads } from '@site/src/hooks/useNugetDownloads';
import { useGitHubStars } from '@site/src/hooks/useGitHubStars';

import styles from './index.module.css';

const GitHubIcon = () => (
  <svg viewBox="0 0 24 24" width="16" height="16" fill="currentColor" style={{verticalAlign: 'middle', marginRight: 6}}>
    <path d="M12 0C5.37 0 0 5.37 0 12c0 5.31 3.435 9.795 8.205 11.385.6.105.825-.255.825-.57 0-.285-.015-1.23-.015-2.235-3.015.555-3.795-.735-4.035-1.41-.135-.345-.72-1.41-1.23-1.695-.42-.225-1.02-.78-.015-.795.945-.015 1.62.87 1.845 1.23 1.08 1.815 2.805 1.305 3.495.99.105-.78.42-1.305.765-1.605-2.67-.3-5.46-1.335-5.46-5.925 0-1.305.465-2.385 1.23-3.225-.12-.3-.54-1.53.12-3.18 0 0 1.005-.315 3.3 1.23.96-.27 1.98-.405 3-.405s2.04.135 3 .405c2.295-1.56 3.3-1.23 3.3-1.23.66 1.65.24 2.88.12 3.18.765.84 1.23 1.905 1.23 3.225 0 4.605-2.805 5.625-5.475 5.925.435.375.81 1.095.81 2.22 0 1.605-.015 2.895-.015 3.3 0 .315.225.69.825.57A12.02 12.02 0 0 0 24 12c0-6.63-5.37-12-12-12z"/>
  </svg>
);

const StarIcon = () => (
  <svg viewBox="0 0 24 24" width="13" height="13" fill="currentColor">
    <path d="M12 2l3.09 6.26L22 9.27l-5 4.87 1.18 6.88L12 17.77l-6.18 3.25L7 14.14 2 9.27l6.91-1.01L12 2z"/>
  </svg>
);

const heroCode = `var pipeline = new PipelineBuilder<double>()
    .ApplyCrispData(problem =>
    {
        problem.WithMatrix(matrix);
        problem.AddCriterion(c =>
        {
            c.WithName("Price");
            c.WithType(CriterionType.Cost);
            c.WithWeight(0.3);
        });
        // ...more criteria
    })
    .ApplyNormalizationStep(n => n.WithMethod(NormalizationMethod.Vector))
    .Build();

var vikor = new VikorMethodBuilder<double>()
    .WithParameters(p => p.WithV(0.5))
    .Build();

if (!pipeline.IsSuccess(out var executor)) return;
var ranking = executor.Execute(vikor);`;

// VIKOR (v = 0.5) on the 5×3 matrix from the Pipeline quick example. Lower Q is better.
const ranking = [
  { name: 'A5', q: 0.0 },
  { name: 'A4', q: 0.389 },
  { name: 'A1', q: 0.591 },
  { name: 'A3', q: 0.883 },
  { name: 'A2', q: 0.992 },
];

function InstallCommand() {
  const command = 'dotnet add package McdaToolkit';
  const [copied, setCopied] = useState(false);

  const markCopied = () => {
    setCopied(true);
    setTimeout(() => setCopied(false), 1500);
  };

  // navigator.clipboard exists only in secure contexts (https, localhost),
  // so fall back to a hidden textarea when the site is served over plain http.
  const fallbackCopy = () => {
    const textarea = document.createElement('textarea');
    textarea.value = command;
    textarea.setAttribute('readonly', '');
    textarea.style.position = 'fixed';
    textarea.style.opacity = '0';
    document.body.appendChild(textarea);
    textarea.select();
    const ok = document.execCommand('copy');
    document.body.removeChild(textarea);
    if (ok) markCopied();
  };

  const copy = () => {
    if (navigator.clipboard && window.isSecureContext) {
      navigator.clipboard.writeText(command).then(markCopied, fallbackCopy);
    } else {
      fallbackCopy();
    }
  };

  return (
    <button type="button" className={styles.install} onClick={copy} aria-label="Copy install command">
      <span className={styles.installPrompt}>$</span>
      <code>{command}</code>
      <span className={styles.installCopy}>{copied ? 'Copied' : 'Copy'}</span>
    </button>
  );
}

function HeroWindow() {
  return (
    <div className={styles.window}>
      <div className={styles.windowBar}>
        <span className={styles.dot} />
        <span className={styles.dot} />
        <span className={styles.dot} />
        <span className={styles.windowTab}>Program.cs</span>
      </div>
      <div className={styles.windowBody}>
        <div className={styles.windowCode}>
          <CodeBlock language="csharp">{heroCode}</CodeBlock>
        </div>
        <div className={styles.windowResult}>
          <div className={styles.resultHeader}>
            <span>Ranking · VIKOR</span>
            <span className={styles.resultHint}>lower Q is better</span>
          </div>
          <ol className={styles.resultList}>
            {ranking.map((alt, i) => (
              <li key={alt.name} className={clsx(styles.resultRow, i === 0 && styles.resultBest)}>
                <span className={styles.resultRank}>{i + 1}</span>
                <span className={styles.resultName}>{alt.name}</span>
                <span className={styles.resultTrack}>
                  <span
                    className={styles.resultBar}
                    style={{ width: `${Math.max(4, (1 - alt.q) * 100)}%`, animationDelay: `${0.6 + i * 0.12}s` }}
                  />
                </span>
                <span className={styles.resultValue}>{alt.q.toFixed(3)}</span>
              </li>
            ))}
          </ol>
          <div className={styles.resultFooter}>
            Compromise solution: <strong>A5</strong>
          </div>
        </div>
      </div>
    </div>
  );
}

function HomepageHeader() {
  const version = useNugetVersion('McdaToolkit');
  const downloads = useNugetDownloads('McdaToolkit');
  const stars = useGitHubStars('SarcasticMoose/mcda-toolkit');

  return (
    <header className={styles.hero}>
      <div className={styles.grid} aria-hidden />
      <div className={styles.glow} aria-hidden />

      <div className={clsx('container', styles.heroInner)}>
        <Link to="/docs/extensions/algorithms/crisp/topsis" className={styles.announce}>
          <span className={styles.announceTag}>New</span>
          <span className={styles.announceText}>TOPSIS is now available as an extension</span>
          <span className={styles.announceArrow}>→</span>
        </Link>

        <Heading as="h1" className={styles.title}>
          Multi-criteria decisions,
          <br />
          <span className={styles.titleAccent}>as a pipeline.</span>
        </Heading>

        <p className={styles.subtitle}>
          MCDA Toolkit is an open-source .NET library for ranking alternatives.
          <span className={styles.subtitleMore}>
            {' '}Describe the problem, add preprocessing steps and rank the alternatives with a decision method.
          </span>
        </p>

        <div className={styles.actions}>
          <Link className={clsx('button button--primary button--lg', styles.primaryBtn)} to="/docs/intro">
            Introduction
          </Link>
          <Link
            className={clsx('button button--outline button--lg', styles.githubBtn)}
            href="https://github.com/SarcasticMoose/mcda-toolkit">
            <GitHubIcon />GitHub
          </Link>
        </div>

        <InstallCommand />

        <div className={styles.badges}>
          <span className={clsx(styles.badge, styles.badgeVersion)}>v{version}</span>
          {downloads && <span className={styles.badge}>⬇ {downloads} downloads</span>}
          {stars && <span className={clsx(styles.badge, styles.badgeStars)}><StarIcon /> {stars}</span>}
          <span className={styles.badge}>MPL-2.0</span>
        </div>

        <HeroWindow />
      </div>
    </header>
  );
}

export default function Home(): ReactNode {
  const { siteConfig } = useDocusaurusContext();
  return (
    <Layout
      title={siteConfig.title}
      description="Multi-criteria decision analysis toolkit for .NET">
      <main>
        <HomepageHeader />
      </main>
    </Layout>
  );
}
