import RatingStars from './RatingStars'

export default function CommentItem({ comment, canDelete, onDelete }) {
  return (
    <div className="border-b py-3 last:border-0">
      <div className="flex items-center justify-between">
        <div className="flex items-center gap-3">
          <div className="flex h-8 w-8 items-center justify-center rounded-full bg-gray-200 text-sm font-semibold">
            {comment.studentName?.[0] || '?'}
          </div>
          <div>
            <div className="font-medium">{comment.studentName}</div>
            <div className="text-xs text-gray-500">{new Date(comment.createdAtUtc).toLocaleString()}</div>
          </div>
        </div>
        <RatingStars value={comment.rating} editable={false} size="sm" />
      </div>
      <p className="mt-2 whitespace-pre-line text-sm text-gray-800">{comment.commentText}</p>
      {canDelete && (
        <div className="mt-2 text-right">
          <button className="btn" onClick={() => onDelete?.(comment.id)}>Sil</button>
        </div>
      )}
    </div>
  )
}


