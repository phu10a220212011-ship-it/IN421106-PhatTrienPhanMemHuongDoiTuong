
# CLASS DIAGRAM - EDUHUB

```mermaid
classDiagram

class Member {
    +Guid Id
    +string Name
    +string Email
    +string StudentCode
    +DateTime JoinedAt
    +Create()
    +IsActive()
}

class Club {
    +Guid Id
    +string Name
    +string Description
    +DateTime CreatedAt
    +List~Member~ Members
    +Create()
    +AddMember(Member)
    +MemberCount()
}

class Event {
    +Guid Id
    +Guid ClubId
    +string Title
    +DateTime Date
    +int Capacity
    +bool IsOnline
    +Create()
    +HasCapacity(int)
}

class Registration {
    +Guid Id
    +Guid MemberId
    +Guid EventId
    +DateTime RegisteredAt
    +RegistrationStatus Status
    +Create()
    +Confirm()
    +Cancel()
}

class CheckIn {
    +Guid Id
    +Guid RegistrationId
    +DateTime CheckedInAt
    +CheckInMethod Method
    +Create()
    +Summary()
}

Club "1" --> "*" Member
Club "1" --> "*" Event
Member "1" --> "*" Registration
Event "1" --> "*" Registration
Registration "1" --> "0..1" CheckIn
```
