import RatingStars from './RatingStars'

export default function RatingSummary({ average = 0, count = 0 }) {
  const avgFixed = Number(average || 0).toFixed(2)
  return (
    <div className="flex items-center gap-3">
      <RatingStars value={Math.round(average || 0)} editable={false} size="lg" />
      <div className="text-sm text-gray-700">
        <span className="font-semibold">{avgFixed}</span>
        <span className="ml-2">({count} değerlendirme)</span>
      </div>
    </div>
  )
}


