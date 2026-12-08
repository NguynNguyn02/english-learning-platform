# Schema dữ liệu đề (AI xuất ra)

AI đọc tài liệu và trả về JSON đúng schema dưới đây. Giáo viên sau đó tích chọn đáp án đúng (`isCorrect`) trước khi lưu đề.

```json
{
  "title": "Unit 5 - Vocabulary test",
  "sourceDocumentId": "doc_123",
  "sections": [
    {
      "instruction": "Choose the correct answer.",
      "questions": [
        {
          "type": "multiple_choice",
          "prompt": "She ___ to school every day.",
          "choices": [
            { "id": "A", "text": "go", "isCorrect": false },
            { "id": "B", "text": "goes", "isCorrect": true },
            { "id": "C", "text": "going", "isCorrect": false },
            { "id": "D", "text": "gone", "isCorrect": false }
          ],
          "aiSuggestedAnswer": "B",
          "points": 1,
          "explanation": "Chủ ngữ số ít, thì hiện tại đơn."
        }
      ]
    }
  ]
}
```

## Loại câu hỏi
| `type` | Mô tả | Đáp án |
|---|---|---|
| `multiple_choice` | Chọn 1 đáp án | `choices[].isCorrect` (đúng 1) |
| `multiple_select` | Chọn nhiều đáp án | `choices[].isCorrect` (1 hoặc nhiều) |
| `true_false` | Đúng / Sai | `choices` gồm True, False |
| `fill_blank` | Điền từ | `acceptedAnswers: string[]` |
| `matching` | Ghép cặp | `pairs: [{left, right}]` |

## Quy tắc
- `aiSuggestedAnswer` chỉ là gợi ý; điểm chấm dựa trên `isCorrect` do giáo viên xác nhận.
- Đề chỉ được giao khi mọi câu có ít nhất một đáp án đúng.
