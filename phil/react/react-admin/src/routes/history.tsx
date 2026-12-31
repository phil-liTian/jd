/*
 * @Author: phil
 * @Date: 2025-06-23 21:16:16
 */
import React, { useState, useLayoutEffect } from 'react';
import { Router } from 'react-router-dom';
import { createBrowserHistory } from 'history';
export const history = createBrowserHistory();

export const HistoryRouter = ({ children }) => {
  const [state, setState] = useState({
    location: history.location,
    action: history.action,
  });

  useLayoutEffect(() => {
    history.listen(setState);
  }, [history]);

  return React.createElement(Router, Object.assign({ navigator: history, children }, state));
};
