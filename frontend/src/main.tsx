import { StrictMode } from 'react'
import { createRoot } from 'react-dom/client'
import './index.css'
import App from './App.tsx'
import * as objectservice from './services/objectService.ts'

// Temporary testing environment through browser console
if (import.meta.env.DEV) {
  (window as any).objectService = objectservice
}

createRoot(document.getElementById('root')!).render(
  <StrictMode>
    <App />
  </StrictMode>,
)