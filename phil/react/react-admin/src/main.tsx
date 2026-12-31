/*
 * @Author: phil
 * @Date: 2025-06-20 13:39:15
 */
import { StrictMode } from 'react';
import { createRoot } from 'react-dom/client';
import { Provider } from 'react-redux';
import store from '@s/index';
import '@phil/mock';
import App from './App.tsx';
import './styles/index.less';

createRoot(document.getElementById('root')!).render(
  <Provider store={store}>
    <StrictMode>
      <App />
    </StrictMode>
  </Provider>,
);
