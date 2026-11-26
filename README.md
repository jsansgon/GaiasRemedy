# Gaia's Remedy

Versió alpha de la demo de _Gaia's Remedy_, un videojoc 2D d'exploració i narrativa amb estètica *cozy pixel art*, desenvolupat amb Unity per al Treball de Fi de Grau d'Enginyeria Informàtica (UOC).

## Descripció

La mare de la Gaia està malalta i només les plantes sagrades de la vall la poden curar. Però cada planta que s'arrenca debilita la terra: els colors s'apaguen, els arbres s'assequen i la gent del poble emmalalteix. La Gaia haurà de triar entre salvar la seva mare a qualsevol preu o trobar una manera de curar-la sense trencar l'equilibri de la natura.

## Contingut de la demo

- **7 zones**: casa de la Gaia, hivernacle, poble, bosc, camí del llac i camí del camp.
- **Cicle de temps**: 7 dies de joc (1 minut real per dia) amb cicle dia/nit.
- **Degradació ambiental**: en arrencar una planta, l'entorn es desatura de manera gradual i els arbres s'assequen; tornar-la al seu lloc ho reverteix.
- **Dos inventaris**: la bossa de plantes de la Gaia i una llista d'objectes clau.
- **La Rosemary**: NPC amb estats (sana, malalta, absent i recuperada) i una missió (el "!" indica que té alguna cosa per a tu).
- **Cuina**: l'olla permet preparar un te d'herbes o el remei per la mare una vegada tenim dues plantes sagrades a l'inventari.
- **Hivernacle**: una taula de botànica on deixar les plantes i fusionar les llavors per obtenir una planta nova.
- **Obstacles**: joncs que cal tallar i una tanca tancada que amaga un lloc especial.
- **3 finals**: Egoista, Harmonia i Temps esgotat.

## Controls

| Acció | Teclat |
|---|---|
| Moure la Gaia | **WASD** o **fletxes** |
| Interactuar / parlar | **E** |
| Avançar el diàleg | **E**, **Espai**, **Retorn** o clic |
| Pausa | **Esc** |

Els menús es poden fer servir amb teclat o amb ratolí.

## Executar el joc

Descarrega la versió corresponent al teu sistema operatiu des de **Releases**:

- **Windows**: descomprimeix el ZIP i executa `GaiasRemedy.exe`.
- **macOS**: descomprimeix el ZIP i obre `GaiasRemedy.app`.

## Guia

Tens **7 dies** per curar la mare de la Gaia. Cada planta sagrada que arrenques fa perdre color a la vall i emmalaltir la gent; si la tornes al seu forat, es recupera.

1. Ves al **bosc** (oest del poble) i arrenca la **Sunpetal**.
2. La **Rosemary** emmalalteix i apareix amb un **"!"**: parla-hi i et dona unes **herbes**.
3. A casa, prepara el **te** a l'olla de la cuina i porta'l a la Rosemary. A canvi et dona la **falç**.
4. Al **camí del llac** (est), talla els joncs amb la falç i arrenca la **Tidebloom**.

**Final Egoista**: amb les dues plantes a la bossa, prepara el **remei** a l'olla.

**Final Harmonia**:
1. A l'**hivernacle** (porta del fons de casa), deixa les dues plantes en una taula i fes la **fusió**: obtens una llavor i s'obre la tanca del **camp** (nord).
2. Planta la llavor al forat de darrere la tanca.
3. Recupera les plantes de la taula i torna-les al seu lloc original.

**Temps esgotat**: si passen els 7 dies sense arribar a cap altre final.

## Obrir el projecte

1. Obre la carpeta amb **Unity 6000.6.8f1** (Universal Render Pipeline 2D).
2. Obre `Assets/Scenes/Scene_MainMenu.unity` i prem **Play**.

## Estat del projecte

Demo acadèmica en desenvolupament.

## Desenvolupat amb

- Unity 6
- C#

## Autoria

Jesús Sans González
