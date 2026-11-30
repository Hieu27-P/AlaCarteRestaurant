import type { ReactNode } from 'react';
import { Toaster } from 'sonner';

interface AppProviderProps {
  children: ReactNode;
}

export function AppProvider({ children }: AppProviderProps) {
  return (
    <>
      {children}
      <Toaster
        position="top-right"
        toastOptions={{
          style: {
            border: '1px solid var(--color-slate-200)',
            borderRadius: '6px',
            boxShadow: 'none',
            fontSize: '14px',
          },
        }}
      />
    </>
  );
}
