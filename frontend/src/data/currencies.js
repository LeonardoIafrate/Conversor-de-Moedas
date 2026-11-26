// Moedas suportadas. Todas possuem par com o Real (XXX-BRL) na AwesomeAPI,
// o que permite converter entre quaisquer duas delas usando o BRL como ponte.
export const CURRENCIES = [
  { code: 'BRL', name: 'Real Brasileiro', flag: '🇧🇷', decimals: 2 },
  { code: 'USD', name: 'Dólar Americano', flag: '🇺🇸', decimals: 2 },
  { code: 'EUR', name: 'Euro', flag: '🇪🇺', decimals: 2 },
  { code: 'GBP', name: 'Libra Esterlina', flag: '🇬🇧', decimals: 2 },
  { code: 'JPY', name: 'Iene Japonês', flag: '🇯🇵', decimals: 0 },
  { code: 'CAD', name: 'Dólar Canadense', flag: '🇨🇦', decimals: 2 },
  { code: 'AUD', name: 'Dólar Australiano', flag: '🇦🇺', decimals: 2 },
  { code: 'CHF', name: 'Franco Suíço', flag: '🇨🇭', decimals: 2 },
  { code: 'CNY', name: 'Yuan Chinês', flag: '🇨🇳', decimals: 2 },
  { code: 'ARS', name: 'Peso Argentino', flag: '🇦🇷', decimals: 2 },
  { code: 'BTC', name: 'Bitcoin', flag: '₿', decimals: 8 },
  { code: 'ETH', name: 'Ethereum', flag: 'Ξ', decimals: 6 },
]

export const BASE = 'BRL'

export const findCurrency = (code) => CURRENCIES.find((c) => c.code === code)
