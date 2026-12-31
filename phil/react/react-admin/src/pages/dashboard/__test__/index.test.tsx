/*
 * @Author: phil
 * @Date: 2025-07-07 20:12:18
 */
import { render, screen } from '@testing-library/react';
import '@testing-library/jest-dom';
import Dashboard from '../index';

describe('Dashboard Component', () => {
  it('renders without crashing', () => {
    render(<Dashboard />);
    expect(screen.getByText('dashboard')).toBeInTheDocument();
  });

  it('has correct text content', () => {
    render(<Dashboard />);
    const dashboardElement = screen.getByText('dashboard');
    expect(dashboardElement).toHaveTextContent('dashboard');
  });

  it('is contained within a div', () => {
    render(<Dashboard />);
    const dashboardElement = screen.getByText('dashboard');
    expect(dashboardElement.tagName).toBe('DIV');
  });
});
