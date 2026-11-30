# Pong

Yapay sinir ağıyla kontrol edilen pin-pon raketi. Proje Unity 6000.6.2f1 ile açılır, sahne `Assets/Pong/Scenes/Pong.unity`.

Play'e basınca raket oynadıkça öğrenir. Yakalanan ve kaçırılan top sayısı Brain nesnesinin Inspector'ında görünür. Öğrenme hızı `Brain.cs` içindeki `new ANN(6, 1, 1, 4, 0.001)` satırından değiştirilir.
