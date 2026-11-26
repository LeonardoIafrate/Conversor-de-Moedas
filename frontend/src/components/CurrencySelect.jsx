import { useEffect, useRef, useState } from 'react'
import { CURRENCIES, findCurrency } from '../data/currencies'

export default function CurrencySelect({ label, value, onChange, exclude }) {
  const [open, setOpen] = useState(false)
  const [query, setQuery] = useState('')
  const rootRef = useRef(null)
  const searchRef = useRef(null)
  const selected = findCurrency(value)

  useEffect(() => {
    if (!open) return
    searchRef.current?.focus()
    const onClick = (e) => !rootRef.current?.contains(e.target) && setOpen(false)
    const onKey = (e) => e.key === 'Escape' && setOpen(false)
    document.addEventListener('mousedown', onClick)
    document.addEventListener('keydown', onKey)
    return () => {
      document.removeEventListener('mousedown', onClick)
      document.removeEventListener('keydown', onKey)
    }
  }, [open])

  const term = query.trim().toLowerCase()
  const options = CURRENCIES.filter(
    (c) => !term || c.code.toLowerCase().includes(term) || c.name.toLowerCase().includes(term),
  )

  const pick = (code) => {
    onChange(code)
    setOpen(false)
    setQuery('')
  }

  return (
    <div className="select" ref={rootRef}>
      <span className="field-label">{label}</span>
      <button
        type="button"
        className="select-trigger"
        aria-haspopup="listbox"
        aria-expanded={open}
        onClick={() => setOpen((o) => !o)}
      >
        <span className="flag" aria-hidden>{selected.flag}</span>
        <span className="select-text">
          <strong>{selected.code}</strong>
          <small>{selected.name}</small>
        </span>
        <svg className="chevron" viewBox="0 0 20 20" aria-hidden>
          <path d="M5 7.5l5 5 5-5" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" />
        </svg>
      </button>

      {open && (
        <div className="select-menu">
          <input
            ref={searchRef}
            className="select-search"
            placeholder="Buscar moeda…"
            value={query}
            onChange={(e) => setQuery(e.target.value)}
            onKeyDown={(e) => e.key === 'Enter' && options[0] && pick(options[0].code)}
          />
          <ul role="listbox" aria-label={label}>
            {options.map((c) => (
              <li key={c.code}>
                <button
                  type="button"
                  role="option"
                  aria-selected={c.code === value}
                  className={c.code === value ? 'active' : ''}
                  disabled={c.code === exclude}
                  onClick={() => pick(c.code)}
                >
                  <span className="flag" aria-hidden>{c.flag}</span>
                  <strong>{c.code}</strong>
                  <small>{c.name}</small>
                </button>
              </li>
            ))}
            {options.length === 0 && <li className="empty">Nenhuma moeda encontrada</li>}
          </ul>
        </div>
      )}
    </div>
  )
}
