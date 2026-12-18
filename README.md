# System Integration (SYS)

This repository contains the exam project for the course "System Integration" (SYS). The chosen topic for this project is:

> **One backend, two very different screens**
>
> A mobile event app needs a compact programme while an organiser dashboard needs attendance and venue details.
> 
> Implement one Backend-for-Frontend endpoint that aggregates two services. 
> 
> Compare it with direct client calls, including latency, partial failures and authentication boundaries.

## Setup guide
1. Create a `.env` file in the root of the project.

<br>

2. Copy the contents of `.env.example` into the `.env` file and fill the values. For the JWT key, generate a random 256-bit (32-byte) key.

For development, you can use the following values.

```env
ATTENDANCE_USER=postgres
ATTENDANCE_PASSWORD=postgres
ATTENDANCE_DB=attendancevenue

EVENT_USER=postgres
EVENT_PASSWORD=postgres
EVENT_DB=event

EVENT_DB_CONNECTION_STRING=Host=event-db;Port=5432;Database=event;Username=postgres;Password=postgres
ATTENDANCE_DB_CONNECTION_STRING=Host=attendancevenue-db;Port=5432;Database=attendancevenue;Username=postgres;Password=postgres

JWT_KEY=9e6769b0cba3fefc0053dcbdb97eff8c3cc2152f1567546d2a44d680d66c691b
```

<br>

3. Run `docker compose up -d` to start the containers.

<br>

4. Connect to both databases and run the SQL scripts in each project to create tables and seed data.

You can find the SQL scripts in the following locations:
- [Event DB](EventService/Repository/db-schema.sql)

- [Attendance Venue DB](AttendanceVenueService/Repository/db-schema.sql)

<br>

5. Go to 'http://localhost:5004/swagger' to see the AuthService Swagger UI. Use the `/Auth` endpoint to generate a JWT token for testing. Remember to include correct claims in the request body.

```json
{
  "claims": {
  "role": "Organiser"
  }
}
```

<br>

6. Go to 'http://localhost:5003/graphql' to see the Backend-for-Frontend GraphQL. Set the JWT token in settings under the 'Authorization' tab as type 'Bearer'.

<br>

7. Set the wanted query in the GraphQL playground and execute it. You can test both the mobile and organiser queries.

Example queries:

```graphql
query{
    mobileProgramme
    {
        title
        description
        startTime
        endTime
        venueName
    }
}


query{
  organiserDetails(eventId: "event-001")
  {
    venue{
      name
      location
      capacity
    }
    event{
      title
      description
      startTime
      endTime
    }
    attendances
  }
}
```

The mobileProgramme does not require any authorization, while the organiserDetails query requires the 'Organiser' role claim.













