import { createBrowserRouter, RouterProvider, Navigate } from 'react-router-dom'
import Layout from './components/Layout'
import ProtectedRoute from './components/ProtectedRoute'
import LoginPage from './features/auth/LoginPage'
import KnowledgePage from './features/knowledge/KnowledgePage'
import SessionsPage from './features/sessions/SessionsPage'
import StatsPage from './features/stats/StatsPage'
import ChatPage from './features/chat/ChatPage'

const router = createBrowserRouter(
  [
    { path: '/login', element: <LoginPage /> },
    { path: '/chat', element: <ChatPage /> },
    {
      path: '/',
      element: <ProtectedRoute><Layout /></ProtectedRoute>,
      children: [
        { index: true, element: <Navigate to="/knowledge" replace /> },
        { path: 'knowledge', element: <KnowledgePage /> },
        { path: 'sessions', element: <SessionsPage /> },
        { path: 'stats', element: <StatsPage /> },
      ],
    },
  ],
  { basename: '/a/diagnoseassistant' }
)

export default function App() {
  return <RouterProvider router={router} />
}