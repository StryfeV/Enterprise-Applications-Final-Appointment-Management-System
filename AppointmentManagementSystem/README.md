# Project Description
This is Stryfe and Arron's Appointment Management System, built for the final project of Enterprise Application Development. This system allows
users to manage appointments efficiently, providing features such as scheduling, rescheduling, and canceling appointments.
It also features user authentication, ensuring that only authorized users and manage and access their appointments.

# Roles
Backend - Stryfe 
Frontend - Aaron

# How to run
Empty for now, FILL IN ONCE COMPLETE

# How to test the backend through powershell:
1. Test swagger: Invoke-WebRequest http://localhost:5045/swagger/index.html
2. Test seeded admin account: Username: admin
Password: Admin@123
3. Run: $loginBody = @{
    username = "admin"
    password = "Admin@123"
} | ConvertTo-Json

$login = Invoke-RestMethod `
    -Uri "http://localhost:5045/api/auth/login" `
    -Method Post `
    -ContentType "application/json" `
    -Body $loginBody

$login

4. Save the JWT token for requests later on:
$headers = @{
    Authorization = "Bearer $($login.accessToken)"
}

5. Test unauthenticated access: try {
    Invoke-RestMethod `
        -Uri "http://localhost:5045/api/tasks?page=1&pageSize=20" `
        -Method Get
}
catch {
    $_.Exception.Response.StatusCode.value__
}

View task titles with: $tasks.data | Select-Object id, title, appointmentStatus

6. Get all tasks: $tasks = Invoke-RestMethod `
    -Uri "http://localhost:5045/api/tasks?page=1&pageSize=20" `
    -Headers $headers `
    -Method Get

$tasks

7. Test filtering and search: Invoke-RestMethod `
    -Uri "http://localhost:5045/api/tasks?page=1&pageSize=20&status=Scheduled" `
    -Headers $headers `
    -Method Get

Search by title or description:
Invoke-RestMethod `
    -Uri "http://localhost:5045/api/tasks?page=1&pageSize=20&search=API" `
    -Headers $headers `
    -Method Get

8. Create a task: $now = [DateTime]::UtcNow

$newTask = @{
    title = "PowerShell API test"
    description = "Created from Invoke-RestMethod."
    appointmentStatus = "Scheduled"
    createdById = 1
    assignedToId = 2
    startDateTime = $now.AddHours(1).ToString("o")
    endDateTime = $now.AddHours(2).ToString("o")
} | ConvertTo-Json

$createdTask = Invoke-RestMethod `
    -Uri "http://localhost:5045/api/tasks" `
    -Headers $headers `
    -Method Post `
    -ContentType "application/json" `
    -Body $newTask

$createdTask
