export default function RatingStars({ value = 0, editable = false, onChange, size = 'md' }) {
  const stars = [1, 2, 3, 4, 5]
  const cls = size === 'sm' ? 'text-sm' : size === 'lg' ? 'text-2xl' : 'text-xl'
  return (
    <div className="flex items-center gap-1" aria-label={`Rating: ${value} of 5`}>
      {stars.map((s) => (
        <button
          key={s}
          type="button"
          role={editable ? 'button' : 'presentation'}
          aria-label={`${s} star`}
          disabled={!editable}
          onMouseEnter={() => { if (editable && onChange) onChange(s) }}
          onClick={() => { if (editable && onChange) onChange(s) }}
          className={`${cls} ${editable ? 'cursor-pointer' : 'cursor-default'}`}
        >
          <span className={s <= value ? 'text-yellow-500' : 'text-gray-300'}>★</span>
        </button>
      ))}
    </div>
  )
}


