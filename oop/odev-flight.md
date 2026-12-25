# Uçuş Yönetim Sistemi

```mermaid
classDiagram
  class HavaYolu {
    -String id
    -String ad
  }
  class Ucak {
    -String kuyrukNo
    -UcakDurumu durum
  }
  class UcakDurumu {
    <<enumeration>>
    CALISIR
    ONARIMDA
  }
  class UcakTipi {
    -String model
    -int gerekenPilotSayisi
  }
  class Ucus {
    -String id
    -DateTime kalkisSaati
    -DateTime inisSaati
  }
  class Havaalani {
    -String id
    -String ad
  }
  class Pilot {
    -String lisansNo
    -String ad
  }
  HavaYolu "1" o-- "1..*" Ucak
  HavaYolu "1" --> "0..*" Ucus : gerceklestirir
  Ucak --> UcakDurumu
  Ucak "0..*" --> "1" UcakTipi
  Ucus "0..*" --> "1" Ucak
  Ucus "0..*" --> "1" Havaalani : kalkis
  Ucus "0..*" --> "1" Havaalani : inis
  Ucus "0..*" --> "1" Pilot : pilot
  Ucus "0..*" --> "1" Pilot : yardimciPilot
```
