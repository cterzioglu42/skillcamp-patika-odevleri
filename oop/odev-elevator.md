# Asansör Simülasyonu

```mermaid
classDiagram
  class Simulator {
    +calistir()
    -yolcuUret() Yolcu
  }
  class Saat {
    -int zaman
    +ilerlet()
  }
  class Gunluk {
    +kaydet(int zaman, String olay)
  }
  class Bina
  class Kat {
    -int numara
  }
  class Asansor {
    -int mevcutKat
    -Yon yon
    -int kapasite
    +hareketEt()
    +dur()
  }
  class Yon {
    <<enumeration>>
    YUKARI
    ASAGI
    BEKLEMEDE
  }
  class Kapi {
    <<abstract>>
    +ac()
    +kapat()
  }
  class AsansorKapisi
  class KatKapisi
  class Dugme {
    <<abstract>>
    -boolean yanik
    +bas()
  }
  class CagriDugmesi
  class HedefDugmesi
  class KontrolPaneli
  class GostergeIsigi
  class KatZili
  class Yolcu {
    -int kalkisKati
    -int varisKati
  }
  Simulator --> Saat
  Simulator --> Gunluk
  Simulator --> Bina
  Simulator ..> Yolcu : uretir
  Bina "1" *-- "12" Kat
  Bina "1" *-- "5" Asansor
  Asansor --> Yon
  Asansor *-- AsansorKapisi
  Asansor *-- KontrolPaneli
  Asansor *-- GostergeIsigi
  KontrolPaneli *-- HedefDugmesi
  Kat *-- KatKapisi
  Kat *-- CagriDugmesi
  Kat *-- KatZili
  Kapi <|-- AsansorKapisi
  Kapi <|-- KatKapisi
  Dugme <|-- CagriDugmesi
  Dugme <|-- HedefDugmesi
  Asansor "1" o-- "0..6" Yolcu
```

Simülatör saati ilerletir ve olayları zaman damgasıyla günlüğe yazar; yolcuları ve katlarını rastgele sayı üreteci belirler. Bina 12 kat ve 5 asansörden oluşur, her asansör 6 yolcu alır.
