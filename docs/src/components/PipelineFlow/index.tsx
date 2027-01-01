import type { ReactNode } from 'react';
import styles from './styles.module.css';

type Step = {
  title: string;
  api: string;
  text: ReactNode;
};

const steps: Step[] = [
  {
    title: 'Describe the problem',
    api: '.ApplyCrispData(problem => …)',
    text: 'A matrix with one row per alternative, and one criterion per column: name, benefit or cost, weight.',
  },
  {
    title: 'Add preprocessing steps',
    api: '.ApplyNormalizationStep(…)',
    text: 'Steps run in the order you add them. Normalization turns cost criteria into benefit criteria and puts the columns on one scale.',
  },
  {
    title: 'Build and validate',
    api: '.Build()',
    text: (
      <>
        Checks the input once and returns <code>Result&lt;PipelineExecutor&gt;</code>. Bad input gives a failed
        result, not an exception.
      </>
    ),
  },
  {
    title: 'Run a method',
    api: 'executor.Execute(method)',
    text: 'Runs the steps, then the method. The same executor can run several methods on the same data.',
  },
  {
    title: 'Read the result',
    api: 'solved.Solution',
    text: 'Each method returns its own result type, with scores per alternative and the best one.',
  },
];

export default function PipelineFlow(): ReactNode {
  return (
    <ol className={styles.flow}>
      {steps.map((step) => (
        <li key={step.title} className={styles.step}>
          <span className={styles.dot} aria-hidden />
          <div className={styles.head}>
            <span className={styles.title}>{step.title}</span>
            <code className={styles.api}>{step.api}</code>
          </div>
          <p className={styles.text}>{step.text}</p>
        </li>
      ))}
    </ol>
  );
}
