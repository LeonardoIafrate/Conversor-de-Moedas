import { CURRENCIES } from '../data/currencies'
import { formatPercent, formatRate } from '../utils/format'

/** Painel com a cotação de cada moeda frente ao Real. */
export default function MarketList({ rates, onSelect }) {
  const items = CURRENCIES.filter((c) => c.code !== 'BRL')

  return (
    <ul className="market">
      {items.map((c) => {
        const quote = rates?.[c.code]
        const change = quote?.pctChange ?? 0
        return (
          <li key={c.code}>
            <button type="button" onClick={() => onSelect(c.code)} title={`Converter ${c.code} para BRL`}>
              <span className="flag" aria-hidden>{c.flag}</span>
              <span className="market-name">
                <strong>{c.code}</strong>
                <small>{c.name}</small>
              </span>
              <span className="market-value">
                {quote ? `R$ ${formatRate(quote.bid)}` : <span className="skeleton-text" />}
                {quote && (
                  <small className={change >= 0 ? 'pos' : 'neg'}>{formatPercent(change)}</small>
                )}
              </span>
            </button>
          </li>
        )
      })}
    </ul>
  )
}
