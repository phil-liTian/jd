/**
 * @format
 */

import React from 'react';
import {Text} from 'react-native';
import ReactTestRenderer from 'react-test-renderer';
import App from '../App';

test('renders Hello World text', async () => {
  let renderer: ReactTestRenderer.ReactTestRenderer;
  await ReactTestRenderer.act(() => {
    renderer = ReactTestRenderer.create(<App />);
  });

  const textNodes = renderer!.root.findAllByType(Text);
  expect(textNodes[0].props.children).toBe('Hello, World!');
});
