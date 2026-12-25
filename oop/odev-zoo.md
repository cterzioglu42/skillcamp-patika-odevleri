# Hayvanat Bahçesi Yönetimi

```mermaid
classDiagram
  class HayvanatBahcesi {
    +hayvanEkle(Hayvan h)
  }
  class Hayvan {
    <<abstract>>
    #String turAdi
    #double agirlik
    #int yas
    +getDosage() double
    +getFeedSchedule() List
  }
  class At {
    +getDosage() double
    +getFeedSchedule() List
  }
  class Kedigil {
    +getDosage() double
    +getFeedSchedule() List
  }
  class Kemirgen {
    +getDosage() double
    +getFeedSchedule() List
  }
  HayvanatBahcesi "1" o-- "0..*" Hayvan
  Hayvan <|-- At
  Hayvan <|-- Kedigil
  Hayvan <|-- Kemirgen
```

Ortak bilgiler `Hayvan` sınıfındadır. `getDosage` ve `getFeedSchedule` her grupta farklı gerçeklenir (polimorfizm).
