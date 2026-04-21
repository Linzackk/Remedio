import { describe, it, expect, vi } from 'vitest'
import { render, screen, fireEvent } from '@testing-library/react'
import { Button, Badge, StatusBadge, Spinner, Modal, EmptyState, AlertBanner, Card } from '@/components/ui'

// ─── Button ───────────────────────────────────────────────────────────────────
describe('Button', () => {
  it('renders with primary variant by default', () => {
    render(<Button>Clique</Button>)
    const btn = screen.getByRole('button')
    expect(btn).toHaveClass('btn-primary')
    expect(btn).toHaveTextContent('Clique')
  })

  it('renders spinner when loading', () => {
    render(<Button loading>Carregando</Button>)
    expect(screen.getByRole('button').querySelector('.spinner')).toBeTruthy()
  })

  it('is disabled when loading', () => {
    render(<Button loading>Texto</Button>)
    expect(screen.getByRole('button')).toBeDisabled()
  })

  it('is disabled when disabled prop is true', () => {
    render(<Button disabled>Texto</Button>)
    expect(screen.getByRole('button')).toBeDisabled()
  })

  it('calls onClick when clicked', () => {
    const onClick = vi.fn()
    render(<Button onClick={onClick}>Clique</Button>)
    fireEvent.click(screen.getByRole('button'))
    expect(onClick).toHaveBeenCalledOnce()
  })

  it('does not call onClick when disabled', () => {
    const onClick = vi.fn()
    render(<Button disabled onClick={onClick}>Clique</Button>)
    fireEvent.click(screen.getByRole('button'))
    expect(onClick).not.toHaveBeenCalled()
  })

  it('renders secondary variant', () => {
    render(<Button variant="secondary">Texto</Button>)
    expect(screen.getByRole('button')).toHaveClass('btn-secondary')
  })

  it('renders danger variant', () => {
    render(<Button variant="danger">Texto</Button>)
    expect(screen.getByRole('button')).toHaveClass('btn-danger')
  })

  it('renders sm size', () => {
    render(<Button size="sm">Texto</Button>)
    expect(screen.getByRole('button')).toHaveClass('btn-sm')
  })
})

// ─── Badge ────────────────────────────────────────────────────────────────────
describe('Badge', () => {
  it('renders children', () => {
    render(<Badge>Ativo</Badge>)
    expect(screen.getByText('Ativo')).toBeInTheDocument()
  })

  it('applies variant class', () => {
    render(<Badge variant="danger">Crítico</Badge>)
    expect(screen.getByText('Crítico')).toHaveClass('badge-danger')
  })

  it('defaults to neutral variant', () => {
    render(<Badge>Texto</Badge>)
    expect(screen.getByText('Texto')).toHaveClass('badge-neutral')
  })
})

// ─── StatusBadge ──────────────────────────────────────────────────────────────
describe('StatusBadge', () => {
  it('renders with custom color class', () => {
    render(<StatusBadge colorClass="status-pending">Pendente</StatusBadge>)
    const el = screen.getByText('Pendente')
    expect(el).toHaveClass('status-pending')
  })
})

// ─── Spinner ──────────────────────────────────────────────────────────────────
describe('Spinner', () => {
  it('renders spinner div', () => {
    const { container } = render(<Spinner />)
    expect(container.querySelector('.spinner')).toBeTruthy()
  })

  it('applies custom size', () => {
    const { container } = render(<Spinner size={40} />)
    const el = container.querySelector('.spinner') as HTMLElement
    expect(el.style.width).toBe('40px')
  })
})

// ─── Modal ────────────────────────────────────────────────────────────────────
describe('Modal', () => {
  it('renders title and children', () => {
    render(<Modal title="Meu Modal" onClose={() => {}}>Conteúdo</Modal>)
    expect(screen.getByText('Meu Modal')).toBeInTheDocument()
    expect(screen.getByText('Conteúdo')).toBeInTheDocument()
  })

  it('calls onClose when close button clicked', () => {
    const onClose = vi.fn()
    render(<Modal title="Teste" onClose={onClose}>Body</Modal>)
    fireEvent.click(screen.getByLabelText('Fechar'))
    expect(onClose).toHaveBeenCalledOnce()
  })

  it('calls onClose when backdrop is clicked', () => {
    const onClose = vi.fn()
    render(<Modal title="Teste" onClose={onClose}>Body</Modal>)
    fireEvent.click(screen.getByRole('dialog'))
    expect(onClose).toHaveBeenCalled()
  })
})

// ─── EmptyState ───────────────────────────────────────────────────────────────
describe('EmptyState', () => {
  it('renders title', () => {
    render(<EmptyState title="Nenhum dado" />)
    expect(screen.getByText('Nenhum dado')).toBeInTheDocument()
  })

  it('renders description when provided', () => {
    render(<EmptyState title="Nenhum dado" description="Adicione algo" />)
    expect(screen.getByText('Adicione algo')).toBeInTheDocument()
  })

  it('renders action when provided', () => {
    render(<EmptyState title="Vazio" action={<button>Ação</button>} />)
    expect(screen.getByText('Ação')).toBeInTheDocument()
  })

  it('renders custom icon', () => {
    render(<EmptyState icon="🎯" title="Meta" />)
    expect(screen.getByText('🎯')).toBeInTheDocument()
  })
})

// ─── AlertBanner ──────────────────────────────────────────────────────────────
describe('AlertBanner', () => {
  it('renders warn variant', () => {
    const { container } = render(<AlertBanner variant="warn">Aviso</AlertBanner>)
    expect(container.querySelector('.warn')).toBeTruthy()
    expect(screen.getByText('Aviso')).toBeInTheDocument()
  })

  it('renders danger variant', () => {
    const { container } = render(<AlertBanner variant="danger">Perigo</AlertBanner>)
    expect(container.querySelector('.danger')).toBeTruthy()
  })
})

// ─── Card ─────────────────────────────────────────────────────────────────────
describe('Card', () => {
  it('renders children', () => {
    render(<Card>Conteúdo do card</Card>)
    expect(screen.getByText('Conteúdo do card')).toBeInTheDocument()
  })

  it('renders title when provided', () => {
    render(<Card title="Meu Card">Body</Card>)
    expect(screen.getByText('Meu Card')).toBeInTheDocument()
  })

  it('renders action when provided', () => {
    render(<Card title="Card" action={<button>Ação</button>}>Body</Card>)
    expect(screen.getByText('Ação')).toBeInTheDocument()
  })
})
