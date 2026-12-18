CREATE TABLE IF NOT EXISTS venues
(
    id          TEXT PRIMARY KEY,
    name        TEXT NOT NULL,
    location    TEXT NOT NULL,
    capacity    INTEGER NOT NULL,
    created_at  TIMESTAMP WITH TIME ZONE NOT NULL,
    updated_at  TIMESTAMP WITH TIME ZONE NOT NULL
);

CREATE TABLE IF NOT EXISTS attendances
(
    id              TEXT PRIMARY KEY,
    event_id        TEXT NOT NULL,
    attendee_email  TEXT NOT NULL,
    created_at      TIMESTAMP WITH TIME ZONE NOT NULL,
    UNIQUE (event_id, attendee_email)
);

INSERT INTO venues (id, name, location, capacity, created_at, updated_at)
VALUES
    ('venue-001', 'Esbjerg Conference Center', 'Esbjerg, Denmark', 500, NOW(), NOW()),
    ('venue-002', 'Blue Water Arena', 'Esbjerg, Denmark', 18000, NOW(), NOW()),
    ('venue-003', 'Musikhuset Aarhus', 'Aarhus, Denmark', 1200, NOW(), NOW()),
    ('venue-004', 'Odense Congress Center', 'Odense, Denmark', 3000, NOW(), NOW()),
    ('venue-005', 'Copenhagen Event Hall', 'Copenhagen, Denmark', 2500, NOW(), NOW())
ON CONFLICT (id) DO NOTHING;

INSERT INTO attendances (id, event_id, attendee_email, created_at)
VALUES
-- Event 001
('attendance-001', 'event-001', 'john@example.com', NOW()),
('attendance-002', 'event-001', 'emma@example.com', NOW()),
('attendance-003', 'event-001', 'oliver@example.com', NOW()),
('attendance-004', 'event-001', 'sophia@example.com', NOW()),
('attendance-005', 'event-001', 'william@example.com', NOW()),

-- Event 002
('attendance-006', 'event-002', 'john@example.com', NOW()),
('attendance-007', 'event-002', 'charlotte@example.com', NOW()),
('attendance-008', 'event-002', 'noah@example.com', NOW()),
('attendance-009', 'event-002', 'amelia@example.com', NOW()),
('attendance-010', 'event-002', 'james@example.com', NOW()),

-- Event 003
('attendance-011', 'event-003', 'emma@example.com', NOW()),
('attendance-012', 'event-003', 'lucas@example.com', NOW()),
('attendance-013', 'event-003', 'mia@example.com', NOW()),
('attendance-014', 'event-003', 'henry@example.com', NOW()),
('attendance-015', 'event-003', 'ella@example.com', NOW())
ON CONFLICT (id) DO NOTHING;