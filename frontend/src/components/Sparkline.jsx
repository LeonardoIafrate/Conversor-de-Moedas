import { useMemo, useState } from 'react'
import { formatRate, formatShortDate } from '../utils/format'

const W = 560
const H = 140
const PAD = 8

export default function Sparkline({ points, loading }) {
  const [hover, setHover] = useState(null)

  const geometry = useMemo(() => {
    if (points.length < 2) return null
    const values = points.map((p) => p.value)
    const min = Math.min(...values)
    const max = Math.max(...values)
    const range = max - min || 1
    const coords = points.map((p, i) => ({
      ...p,
      x: PAD + (i / (points.length - 1)) * (W - PAD * 2),
      y: PAD + (1 - (p.value - min) / range) * (H - PAD * 2),
    }))
    const line = coords.map((c, i) => `${i ? 'L' : 'M'}${c.x.toFixed(1)},${c.y.toFixed(1)}`).join(' ')
    const area = `${line} L${coords.at(-1).x},${H} L${coords[0].x},${H} Z`
    const up = values.at(-1) >= values[0]
    return { coords, line, area, up, min, max }
  }, [points])

  if (loading && !geometry) return <div className="chart skeleton" />
  if (!geometry) return <div className="chart chart-empty">Histórico indisponível para este par.</div>

  const { coords, line, area, up, min, max } = geometry
  const active = hover ?? coords.at(-1)

  const onMove = (e) => {
    const rect = e.currentTarget.getBoundingClientRect()
    const x = ((e.clientX - rect.left) / rect.width) * W
    const nearest = coords.reduce((a, b) => (Math.abs(b.x - x) < Math.abs(a.x - x) ? b : a))
    setHover(nearest)
  }

  return (
    <div className={`chart ${up ? 'up' : 'down'}`}>
      <div className="chart-head">
        <span>{formatShortDate(active.timestamp)}</span>
        <strong>{formatRate(active.value)}</strong>
        <span className="chart-range">
          mín {formatRate(min)} · máx {formatRate(max)}
        </span>
      </div>
      <div className="chart-plot">
      <svg
        viewBox={`0 0 ${W} ${H}`}
        preserveAspectRatio="none"
        onMouseMove={onMove}
        onMouseLeave={() => setHover(null)}
        role="img"
        aria-label="Gráfico da cotação nos últimos dias"
      >
        <defs>
          <linearGradient id="area" x1="0" y1="0" x2="0" y2="1">
            <stop offset="0%" stopColor="currentColor" stopOpacity="0.35" />
            <stop offset="100%" stopColor="currentColor" stopOpacity="0" />
          </linearGradient>
        </defs>
        <path d={area} fill="url(#area)" />
        <path d={line} fill="none" stroke="currentColor" strokeWidth="2.5" vectorEffect="non-scaling-stroke" />
        <line x1={active.x} x2={active.x} y1="0" y2={H} className="chart-cursor" vectorEffect="non-scaling-stroke" />
      </svg>
      <span className="chart-dot" style={{ left: `${(active.x / W) * 100}%`, top: `${(active.y / H) * 100}%` }} />
      </div>
    </div>
  )
}
