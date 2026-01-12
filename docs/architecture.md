# FocusPulse Architecture Diagram

This document contains a high-level overview of the FocusPulse system architecture, illustrating the relationships between the different microservices and components.

## C4 Model - Level 1: System Context

```mermaid
graph TD
    subgraph "FocusPulse System"
        direction LR
        A[Frontend Web/Mobile] --> B{API Gateway};
        B --> C[User Service];
        B --> D[Task Service];
        B --> E[Analytics Service];
        D -- Publishes Events --> F[RabbitMQ];
        E -- Consumes Events --> F;
        C --> G[PostgreSQL];
        D --> G;
        E --> G;
        C --> H[Redis Cache];
    end

    User --> A;

    style User fill:#09f,stroke:#333,stroke-width:2px
```

## Component Descriptions

-   **User**: The end-user of the application, interacting via the web or mobile interface.
-   **Frontend Web/Mobile**: The client-side applications (React and Flutter) that provide the user interface.
-   **API Gateway**: The single entry point for all client requests. It routes traffic to the appropriate microservice and can handle cross-cutting concerns like authentication and rate limiting.
-   **User Service**: Manages user accounts, authentication, and profiles.
-   **Task Service**: Responsible for the core to-do list functionality, including creating, updating, and managing tasks.
-   **Analytics Service**: Consumes events (e.g., `TaskCompleted`) to generate productivity metrics and insights for the user's dashboard.
-   **RabbitMQ**: The message broker that enables asynchronous communication between services.
-   **PostgreSQL**: The primary relational database for persistent storage.
-   **Redis Cache**: Used for in-memory caching to improve performance by reducing database lookups for frequently accessed data.
