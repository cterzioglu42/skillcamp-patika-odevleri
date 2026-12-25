# Üniversite Yönetim Sistemi

```mermaid
classDiagram
  class Universite
  class Derslik
  class Departman
  class Ofis
  class Calisan {
    <<abstract>>
  }
  class Profesor
  class Memur
  Universite "1" *-- "1..*" Derslik
  Universite "1" *-- "1..*" Departman
  Universite "1" *-- "1..*" Ofis
  Universite "1" o-- "1..*" Calisan
  Departman "1" o-- "1..*" Ofis
  Calisan "1..*" --> "1" Ofis : calisir
  Calisan <|-- Profesor
  Calisan <|-- Memur
```

Departman ve derslik üniversitenin parçasıdır (composition); her çalışan bir ofiste çalışır. Profesör ve memur, çalışandan türer.
