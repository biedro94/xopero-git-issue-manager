# Git Issue Manager API

Xopero recruitment task – API for managing issues in GitHub and Bitbucket with the possibility of extending it to other hosting services

## Architecture
- **Hexagonal Architecture** for easy extensibility (ports and adapters)
- **.NET 8** Web API
- **Clean separation** of concerns (Core/Infrastructure/API)

## Features
- ✅ Create/Read/Update/Close issues
- ✅ Support for GitHub and Bitbucket hostings
- ✅ Easy to extend for new Git providers for example Gitlab
- ✅ Integration tests with WireMock

## Configuration
Update `appsettings.json` with your GitHub/Bitbucket data (tokens, usernames etc.)