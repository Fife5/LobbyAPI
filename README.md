# LobbyAPI

A simple API which aims to manage a player lobby inside a database
<br>

## Overview
### Current endpoints
Method | Route | Description
| :--- | :--- | :--- |
POST | /lobbies | Create a lobby
DELETE | /lobbies/delete/{id} | Delete a lobby
GET | /lobbies | List lobbies
GET | /lobbies/{id} | Find a lobby
POST | /lobbies/{id}/join | Join a lobby
POST | /lobbies/{id}/leave | Leave a lobby

See examples in LobbyAPI.http

## Installation
1. Open your terminal:
`git clone https://github.com/Fife5/LobbyAPI/` 
2. Navigate into the project directory:
`cd your-repo-name` 
3. Run:
`dotnet run`

## License

[MIT](https://choosealicense.com/licenses/mit/)