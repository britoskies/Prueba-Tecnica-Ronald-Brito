export function normalizeBetPayload(form, lastSpin) {
  // (1=default, 2=parityAndColor, 3=numberAndColor)
  let kind = 1
  if (form.betKind === 'parityAndColor') kind = 2
  if (form.betKind === 'numberAndColor') kind = 3

  // (1=Red, 2=Black)
  const mapColor = (val) => {
    if (!val) return null
    return val.toLowerCase() === 'red' ? 1 : 2
  }

  // (1=Even, 2=Odd)
  const mapParity = (val) => {
    if (!val) return null
    return val.toLowerCase() === 'even' ? 1 : 2
  }

  return {
    betKind: kind,
    betAmount: Number(form.betAmount),
    number: kind === 3 && form.selectedNumber !== null ? Number(form.selectedNumber) : null,
    color: kind === 1 || kind === 2 || kind === 3 ? mapColor(form.selectedColor) : null,
    parity: kind === 2 ? mapParity(form.selectedParity) : null,
    spinNumber: lastSpin.number,
    spinColor: mapColor(lastSpin.color),
    spinParity: mapParity(lastSpin.parity),
  }
}

export function getColorByNumber(number) {
  if (!number) return null
  return number === 1 ? 'red' : 'black'
}

export function getParityByNumber(number) {
  if (!number) return null
  return number === 1 ? 'even' : 'odd'
}
