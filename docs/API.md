# API Reference

Base URL: `/api/tickets`

## List tickets
`GET /api/tickets?status=New&priority=High&page=1&pageSize=20&search=keyword`

**Response**
```json
{ "total": 123, "items": [ { "id": 1, "title": "…", "status": "New", "priority": "Medium" } ] }
```

## Get ticket
`GET /api/tickets/{id}`

## Create ticket
`POST /api/tickets`
```json
{ "title": "Printer broken", "description": "…", "priority": "High", "assignedTo": "alex", "tags": "hardware,printer" }
```

## Update ticket
`PUT /api/tickets/{id}`

## Update status (workflow)
`PATCH /api/tickets/{id}/status/{status}` where status is one of `New|InProgress|Resolved|Closed`

## Delete ticket
`DELETE /api/tickets/{id}`
