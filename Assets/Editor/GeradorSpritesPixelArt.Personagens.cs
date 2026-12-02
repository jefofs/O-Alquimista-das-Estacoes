using UnityEngine;

public static partial class GeradorSpritesPixelArt
{
    private static void GerarPersonagensEInimigosAnimados(bool sobrescrever)
    {
        GerarPlayerAnimado(sobrescrever);
        GerarSlimeAnimado(sobrescrever);
        GerarEscorpiaoAnimado(sobrescrever);
        GerarEsqueletoOutonoAnimado(sobrescrever);
        GerarEsqueletoFogoAnimado(sobrescrever);
        GerarEspectroAnimado(sobrescrever);
        GerarGolemMagmaAnimado(sobrescrever);
    }

    private static void GerarPlayerAnimado(bool sobrescrever)
    {
        DesenharAlquimistaFrame("Alquimista_Idle_0.png", 0, 0, 0, sobrescrever);
        DesenharAlquimistaFrame("Alquimista_Idle_1.png", 0, 0, 1, sobrescrever);
        DesenharAlquimistaFrame("Alquimista_Walk_0.png", 2, -1, 1, sobrescrever);
        DesenharAlquimistaFrame("Alquimista_Walk_1.png", 0, 0, 0, sobrescrever);
        DesenharAlquimistaFrame("Alquimista_Walk_2.png", -1, 2, 1, sobrescrever);
        DesenharAlquimistaFrame("Alquimista_Walk_3.png", 0, 0, 0, sobrescrever);
    }

    private static void DesenharAlquimistaFrame(string nome, int passoEsqY, int passoDirY, int bobY, bool sobrescrever)
    {
        Texture2D tex = CriarTexturaLimpa(32, 32);
        Color32 bota = new Color32(72, 44, 34, 255);
        Color32 roxoD = new Color32(62, 32, 130, 255);
        Color32 roxoM = new Color32(98, 54, 184, 255);
        Color32 roxoL = new Color32(142, 90, 232, 255);
        Color32 ouro = new Color32(250, 206, 68, 255);
        Color32 gola = new Color32(236, 224, 255, 255);
        Color32 peleM = new Color32(246, 206, 174, 255);
        Color32 peleS = new Color32(224, 176, 144, 255);
        Color32 olho = new Color32(26, 21, 38, 255);
        Color32 brilho = new Color32(255, 255, 255, 255);

        // Botas firmes no y=2
        FillRect(tex, 11, 2 + Mathf.Max(0, passoEsqY), 4, 3, bota);
        FillRect(tex, 17, 2 + Mathf.Max(0, passoDirY), 4, 3, bota);

        // Manto com sombreamento
        FillRect(tex, 10, 4 + bobY, 12, 8, roxoM);
        FillRect(tex, 11, 5 + bobY, 4, 7, roxoL);
        FillRect(tex, 18, 4 + bobY, 4, 7, roxoD);
        // Cinto dourado e gola
        FillRect(tex, 10, 7 + bobY, 12, 2, ouro);
        FillRect(tex, 12, 11 + bobY, 8, 2, gola);

        // Rosto limpo e olhos 2x3 simétricos + brilho branco
        FillRect(tex, 11, 13 + bobY, 10, 6, peleM);
        FillRect(tex, 11, 13 + bobY, 10, 1, peleS);
        FillRect(tex, 12, 14 + bobY, 2, 3, olho); SetPx(tex, 12, 16 + bobY, brilho);
        FillRect(tex, 18, 14 + bobY, 2, 3, olho); SetPx(tex, 18, 16 + bobY, brilho);

        // Chapéu de alquimista pontudo + faixa dourada
        FillRect(tex, 8, 18 + bobY, 16, 2, roxoD);
        FillRect(tex, 10, 19 + bobY, 12, 2, ouro);
        for (int dy = 0; dy < 8; dy++)
        {
            int hw = Mathf.Max(1, 6 - (dy * 5 / 7));
            FillRect(tex, 16 - hw, 21 + bobY + dy, hw * 2, 1, dy < 4 ? roxoM : roxoL);
        }

        AplicarContorno(tex, ContornoEscuro);
        SalvarTextura($"{PastaPixelArt}/{nome}", tex, sobrescrever);
    }

    private static void GerarSlimeAnimado(bool sobrescrever)
    {
        // Frame 0: achatado no chão (y=2), Frame 1: salto alto, Frame 2: aterrissagem
        DesenharSlimeFrame("Slime_0.png", 2, 10.5f, 6.2f, sobrescrever);
        DesenharSlimeFrame("Slime_1.png", 6, 7.2f, 9.2f, sobrescrever);
        DesenharSlimeFrame("Slime_2.png", 2, 11.2f, 5.4f, sobrescrever);
    }

    private static void DesenharSlimeFrame(string nome, int baseY, float rx, float ry, bool sobrescrever)
    {
        Texture2D tex = CriarTexturaLimpa(32, 32);
        Color32 corD = new Color32(196, 46, 20, 255);
        Color32 corM = new Color32(255, 102, 32, 255);
        Color32 corL = new Color32(255, 168, 68, 255);
        Color32 brilho = new Color32(255, 240, 178, 255);
        Color32 olho = new Color32(26, 21, 38, 255);

        float cy = baseY + ry;
        FillEllipse(tex, 16, cy, rx, ry, corD);
        FillEllipse(tex, 15.5f, cy + 1f, rx * 0.85f, ry * 0.82f, corM);
        FillEllipse(tex, 13.5f, cy + ry * 0.35f, rx * 0.45f, ry * 0.35f, corL);
        FillEllipse(tex, 12.0f, cy + ry * 0.45f, 1.8f, 1.2f, brilho);

        int olhoY = Mathf.RoundToInt(cy);
        FillRect(tex, 12, olhoY, 2, 3, olho); SetPx(tex, 12, olhoY + 2, new Color32(255, 255, 255, 255));
        FillRect(tex, 18, olhoY, 2, 3, olho); SetPx(tex, 18, olhoY + 2, new Color32(255, 255, 255, 255));

        AplicarContorno(tex, ContornoEscuro);
        SalvarTextura($"{PastaPixelArt}/{nome}", tex, sobrescrever);
    }

    private static void GerarEscorpiaoAnimado(bool sobrescrever)
    {
        DesenharEscorpiaoFrame("Escorpiao_0.png", 0, false, sobrescrever);
        DesenharEscorpiaoFrame("Escorpiao_1.png", 1, false, sobrescrever);
        DesenharEscorpiaoFrame("Escorpiao_2.png", -1, false, sobrescrever);
        DesenharEscorpiaoFrame("Escorpiao_Dash.png", 0, true, sobrescrever);
        DesenharEscorpiaoFrame("Inimigo_Escorpiao.png", 0, false, sobrescrever);
    }

    private static void DesenharEscorpiaoFrame(string nome, int fasePerna, bool dash, bool sobrescrever)
    {
        Texture2D tex = CriarTexturaLimpa(32, 32);
        Color32 carD = new Color32(168, 42, 24, 255);
        Color32 carM = dash ? new Color32(255, 168, 42, 255) : new Color32(236, 98, 32, 255);
        Color32 ourM = new Color32(255, 198, 54, 255);
        Color32 ourH = new Color32(255, 242, 138, 255);
        Color32 olho = new Color32(255, 250, 210, 255);

        // 6 pernas articuladas alternando nos 3 frames (base encostando y=2)
        for (int i = 0; i < 3; i++)
        {
            int off = ((i + fasePerna) % 2 == 0) ? 1 : -1;
            int yPerna = 3 + i * 3;
            DrawLinePx(tex, 11, yPerna + 2, 6, 2 + i * 2 + Mathf.Max(0, off), carD);
            DrawLinePx(tex, 21, yPerna + 2, 26, 2 + i * 2 + Mathf.Max(0, -off), carD);
        }

        // Corpo segmentado robusto (y=4..14)
        FillEllipse(tex, 16, 8, 6.2f, 5.2f, carD);
        FillEllipse(tex, 16, 9, 5.2f, 4.2f, carM);
        FillRect(tex, 12, 8, 8, 1, carD);
        FillRect(tex, 13, 10, 6, 1, ourM);

        // DUAS PINÇAS GRANDES na frente (esquerda & direita em baixo/frente para leitura clara)
        DrawLinePx(tex, 11, 7, 5, 4, ourM);
        FillEllipse(tex, 5, 4.5f, 3.0f, 2.2f, ourM);
        SetPx(tex, 3, 4, ourH); SetPx(tex, 4, 3, ourH);

        DrawLinePx(tex, 21, 7, 27, 4, ourM);
        FillEllipse(tex, 27, 4.5f, 3.0f, 2.2f, ourM);
        SetPx(tex, 29, 4, ourH); SetPx(tex, 28, 3, ourH);

        // Olhos brilhantes na frente
        FillRect(tex, 13, 6, 2, 2, olho);
        FillRect(tex, 17, 6, 2, 2, olho);

        // CAUDA SEGMENTADA CURVADA POR CIMA DO DORSO terminando em ferrão brilhante
        FillEllipse(tex, 16, 14, 2.5f, 2.2f, carM);
        FillEllipse(tex, 17, 18, 2.4f, 2.2f, ourM);
        FillEllipse(tex, 16.5f, 22, 2.2f, 2.2f, carM);
        FillEllipse(tex, 15, 25.5f, 2.2f, 1.8f, ourM);
        // Ferrão curvado para frente no topo
        DrawLinePx(tex, 14, 26, 10, 24, ourH);
        SetPx(tex, 10, 24, new Color32(255, 255, 240, 255));

        AplicarContorno(tex, ContornoEscuro);
        SalvarTextura($"{PastaPixelArt}/{nome}", tex, sobrescrever);
    }

    private static void GerarEsqueletoOutonoAnimado(bool sobrescrever)
    {
        DesenharEsqueletoFrame("Esqueleto_Outono_0.png", 0, false, sobrescrever);
        DesenharEsqueletoFrame("Esqueleto_Outono_1.png", 1, false, sobrescrever);
        DesenharEsqueletoFrame("Esqueleto_Outono_2.png", -1, false, sobrescrever);
        DesenharEsqueletoFrame("Inimigo_Esqueleto.png", 0, false, sobrescrever);
    }

    private static void GerarEsqueletoFogoAnimado(bool sobrescrever)
    {
        DesenharEsqueletoFrame("Esqueleto_Fogo_0.png", 0, true, sobrescrever);
        DesenharEsqueletoFrame("Esqueleto_Fogo_1.png", 1, true, sobrescrever);
        DesenharEsqueletoFrame("Esqueleto_Fogo_2.png", -1, true, sobrescrever);
    }

    private static void DesenharEsqueletoFrame(string nome, int passo, bool fogo, bool sobrescrever)
    {
        Texture2D tex = CriarTexturaLimpa(32, 32);
        Color32 ossoD = fogo ? new Color32(110, 102, 116, 255) : new Color32(188, 178, 162, 255);
        Color32 ossoM = fogo ? new Color32(166, 156, 174, 255) : new Color32(246, 240, 226, 255);
        Color32 capaD = fogo ? new Color32(94, 18, 18, 255) : new Color32(68, 44, 30, 255);
        Color32 capaM = fogo ? new Color32(154, 34, 26, 255) : new Color32(106, 70, 46, 255);
        Color32 orbita = ContornoEscuro;
        Color32 olhoCor = fogo ? new Color32(255, 162, 34, 255) : new Color32(255, 72, 58, 255);

        // Pernas de osso alternando em y=2..7
        FillRect(tex, 12, 2 + Mathf.Max(0, passo), 2, 5, ossoM);
        FillRect(tex, 17, 2 + Mathf.Max(0, -passo), 2, 5, ossoM);

        // Capa rasgada e caixa torácica (costelas visíveis)
        FillEllipse(tex, 15, 12, 6.0f, 6.2f, capaD);
        FillEllipse(tex, 15, 13, 4.5f, 5.0f, capaM);
        FillRect(tex, 13, 9, 4, 6, ossoD);
        FillRect(tex, 13, 10, 4, 1, ossoM);
        FillRect(tex, 13, 12, 4, 1, ossoM);
        FillRect(tex, 13, 14, 4, 1, ossoM);

        // Crânio nítido com órbitas escuras bem definidas
        FillEllipse(tex, 15, 22, 5.2f, 4.8f, ossoM);
        FillRect(tex, 12, 20, 2, 2, orbita);
        FillRect(tex, 16, 20, 2, 2, orbita);
        SetPx(tex, 13, 21, olhoCor);
        SetPx(tex, 17, 21, olhoCor);
        FillRect(tex, 13, 17, 4, 2, ossoD);
        if (fogo)
        {
            DrawLinePx(tex, 13, 25, 15, 24, new Color32(255, 118, 28, 255));
            SetPx(tex, 15, 26, new Color32(255, 226, 84, 255));
        }

        // Arco de osso / cajado flamejante na mão (direita)
        if (!fogo)
        {
            DrawLinePx(tex, 22, 7, 25, 14, ossoM);
            DrawLinePx(tex, 25, 14, 22, 21, ossoM);
            DrawLinePx(tex, 21, 8, 21, 20, ossoD);
        }
        else
        {
            DrawLinePx(tex, 23, 4, 24, 20, capaD);
            FillEllipse(tex, 24, 22, 2.5f, 2.5f, new Color32(255, 122, 24, 255));
            SetPx(tex, 24, 22, new Color32(255, 238, 118, 255));
        }

        AplicarContorno(tex, ContornoEscuro);
        SalvarTextura($"{PastaPixelArt}/{nome}", tex, sobrescrever);
    }

    private static void GerarEspectroAnimado(bool sobrescrever)
    {
        DesenharEspectroFrame("Espectro_0.png", 0, sobrescrever);
        DesenharEspectroFrame("Espectro_1.png", 1, sobrescrever);
        DesenharEspectroFrame("Espectro_2.png", -1, sobrescrever);
        DesenharEspectroFrame("Inimigo_Espectro.png", 0, sobrescrever);
    }

    private static void DesenharEspectroFrame(string nome, int onda, bool sobrescrever)
    {
        Texture2D tex = CriarTexturaLimpa(32, 32);
        Color32 gD = new Color32(42, 156, 224, 230);
        Color32 gM = new Color32(114, 224, 255, 235);
        Color32 gH = new Color32(226, 252, 255, 245);
        Color32 olho = new Color32(255, 255, 255, 255);

        FillEllipse(tex, 16, 18, 6.8f, 7.2f, gD);
        FillEllipse(tex, 16, 19, 5.2f, 5.6f, gM);
        FillEllipse(tex, 14.5f, 21.5f, 3.0f, 3.0f, gH);

        // Pontas de manto ondulando em y=3..11
        FillRect(tex, 10, 5 + onda, 3, 7, gD);
        FillRect(tex, 15, 3 - onda, 3, 9, gM);
        FillRect(tex, 19, 5 + onda, 3, 7, gD);

        // Braços e flocos de gelo flutuantes
        DrawLinePx(tex, 10, 17, 5, 14 + onda, gM);
        DrawLinePx(tex, 22, 17, 27, 14 - onda, gM);
        SetPx(tex, 6, 24 - onda, gH);
        SetPx(tex, 26, 22 + onda, gH);

        FillRect(tex, 13, 18, 2, 3, olho);
        FillRect(tex, 17, 18, 2, 3, olho);

        AplicarContorno(tex, new Color32(28, 68, 108, 255));
        SalvarTextura($"{PastaPixelArt}/{nome}", tex, sobrescrever);
    }

    private static void GerarGolemMagmaAnimado(bool sobrescrever)
    {
        DesenharGolemFrame("GolemMagma_0.png", 0, 0, sobrescrever);
        DesenharGolemFrame("GolemMagma_1.png", 1, -1, sobrescrever);
        DesenharGolemFrame("GolemMagma_2.png", -1, 1, sobrescrever);
        DesenharGolemFrame("Inimigo_GolemMagma.png", 0, 0, sobrescrever);
    }

    private static void DesenharGolemFrame(string nome, int passoEsq, int passoDir, bool sobrescrever)
    {
        Texture2D tex = CriarTexturaLimpa(32, 32);
        Color32 rD = new Color32(54, 48, 64, 255);
        Color32 rM = new Color32(94, 86, 110, 255);
        Color32 rL = new Color32(132, 122, 152, 255);
        Color32 lava = new Color32(255, 96, 24, 255);
        Color32 brasa = new Color32(255, 226, 82, 255);

        // Pernas pesadas no chão y=2
        FillRect(tex, 10, 2 + Mathf.Max(0, passoEsq * 2), 5, 5, rD);
        FillRect(tex, 17, 2 + Mathf.Max(0, passoDir * 2), 5, 5, rD);

        // Torso massivo
        FillEllipse(tex, 16, 16, 9.5f, 9.5f, rD);
        FillEllipse(tex, 16, 17, 8.2f, 8.0f, rM);
        FillEllipse(tex, 14.5f, 20.5f, 4.8f, 3.6f, rL);

        // Punhos enormes alternando altura
        FillEllipse(tex, 5.5f, 12 + passoEsq * 2, 3.8f, 4.2f, rD);
        FillEllipse(tex, 5.5f, 13 + passoEsq * 2, 2.6f, 3.0f, rM);
        SetPx(tex, 5, 12 + passoEsq * 2, lava);

        FillEllipse(tex, 26.5f, 12 + passoDir * 2, 3.8f, 4.2f, rD);
        FillEllipse(tex, 26.5f, 13 + passoDir * 2, 2.6f, 3.0f, rM);
        SetPx(tex, 26, 12 + passoDir * 2, lava);

        // Rachaduras incandescentes
        DrawLinePx(tex, 11, 14, 15, 12, lava);
        DrawLinePx(tex, 15, 12, 20, 15, lava);
        DrawLinePx(tex, 15, 12, 16, 7, brasa);

        // Olhos de brasa
        FillRect(tex, 12, 19, 3, 2, lava); SetPx(tex, 13, 20, brasa);
        FillRect(tex, 17, 19, 3, 2, lava); SetPx(tex, 18, 20, brasa);

        AplicarContorno(tex, ContornoEscuro);
        SalvarTextura($"{PastaPixelArt}/{nome}", tex, sobrescrever);
    }
}
