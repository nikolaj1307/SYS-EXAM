CREATE TABLE IF NOT EXISTS events
(
    id          TEXT PRIMARY KEY,
    title       TEXT NOT NULL,
    description TEXT NOT NULL,
    venue_id    TEXT NOT NULL,
    start_time  TIMESTAMP WITH TIME ZONE NOT NULL,
    end_time    TIMESTAMP WITH TIME ZONE NOT NULL,
    created_at  TIMESTAMP WITH TIME ZONE NOT NULL,
    updated_at  TIMESTAMP WITH TIME ZONE NOT NULL
);

INSERT INTO events (
    id, title, description, venue_id,
    start_time, end_time, created_at, updated_at
)
VALUES
    (
        'event-001',
        'Tech Conference 2027',
        'A conference covering modern software development, cloud computing and emerging technologies.',
        'venue-001',
        '2027-02-15 09:00:00+01',
        '2027-02-15 17:00:00+01',
        NOW(),
        NOW()
    ),
    (
        'event-002',
        'Summer Music Festival',
        'An outdoor music festival featuring local and international artists.',
        'venue-002',
        '2027-06-20 14:00:00+02',
        '2027-06-20 23:00:00+02',
        NOW(),
        NOW()
    ),
    (
        'event-003',
        'Developer Meetup',
        'A networking event for software developers to share knowledge and discuss new technologies.',
        'venue-003',
        '2027-03-08 18:00:00+01',
        '2027-03-08 21:00:00+01',
        NOW(),
        NOW()
    ),
    (
        'event-004',
        'Business Innovation Summit',
        'A summit exploring innovation, entrepreneurship and digital transformation.',
        'venue-004',
        '2027-09-12 08:30:00+02',
        '2027-09-12 16:30:00+02',
        NOW(),
        NOW()
    ),
    (
        'event-005',
        'Gaming & Technology Expo',
        'An exhibition showcasing gaming hardware, software, esports and technology.',
        'venue-005',
        '2027-11-25 10:00:00+01',
        '2027-11-25 19:00:00+01',
        NOW(),
        NOW()
    )
ON CONFLICT (id) DO NOTHING;