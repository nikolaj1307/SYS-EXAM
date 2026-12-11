CREATE TABLE venues
(
    id          TEXT PRIMARY KEY,
    name        TEXT NOT NULL,
    location    TEXT NOT NULL,
    capacity    INTEGER NOT NULL,
    created_at  TIMESTAMP WITH TIME ZONE NOT NULL,
    updated_at  TIMESTAMP WITH TIME ZONE NOT NULL
);

CREATE TABLE attendances
(
    id TEXT PRIMARY KEY,
    event_id TEXT NOT NULL,
    attendee_email TEXT NOT NULL,
    created_at  TIMESTAMP WITH TIME ZONE NOT NULL,
    UNIQUE (event_id, attendee_email)
)