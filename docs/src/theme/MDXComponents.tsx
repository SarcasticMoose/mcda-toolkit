import type { ComponentProps } from 'react';
import MDXComponents from '@theme-original/MDXComponents';

// Markdown tables get a scroll container: the table always fills the content width,
// and a table wider than the screen scrolls inside the container instead of being clipped.
function Table(props: ComponentProps<'table'>) {
  return (
    <div className="table-scroll">
      <table {...props} />
    </div>
  );
}

export default {
  ...MDXComponents,
  table: Table,
};
