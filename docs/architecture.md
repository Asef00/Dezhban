# Architecture notes

## Service boundaries

| Service | Owns | Persistence |
| --- | --- | --- |
| Mission | Mission details and status transitions | `mission` PostgreSQL database |
| Personnel | Personnel records and mission assignments | `personnel` PostgreSQL database |
| Notification | Notifications derived from mission events | `notification` PostgreSQL database |

Services communicate through HTTP for user initiated CRUD and RabbitMQ for asynchronous mission events. Personnel assignments keep a `MissionId` reference and do not enforce a cross-service database foreign key.

## Mission event delivery

Mission writes an outbox row with each mission write and transactionally saves both. The hosted publisher sends rows to the durable `dezhban.events` topic exchange with the event type as routing key. Notification binds its durable queue to `Mission*`, persists the event using `EventId` as an idempotency key, then acknowledges it. Publisher and consumer retry when RabbitMQ or persistence is unavailable.

Contracts are additive, versioned records in `BuildingBlocks.Contracts`. Consumers should tolerate unknown event versions and fields. API and event payloads contain IDs and display data; no service reads another service's database.

## Local ports

| Component | Port |
| --- | ---: |
| React / Vite | 5173 |
| Mission API | 5046 |
| Personnel API | 5047 |
| Notification API | 5048 |
| RabbitMQ AMQP / management | 5672 / 15672 |
| Mission / Personnel / Notification PostgreSQL | 5433 / 5434 / 5435 |

Compose uses development credentials and is intended for local assignment review.
