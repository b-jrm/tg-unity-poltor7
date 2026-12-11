POLTOR7 - Menu principal con opciones (Unity 6)

INSTALACIÓN
1. Descomprime el paquete en la raíz del proyecto Unity.
2. Espera a que Unity compile.
3. Ejecuta POLTOR7 > Crear escena > Menu principal.
4. Se crea Assets/POLTOR7/Scenes/MainMenu.unity.
5. Añade MainMenu a Build Profiles / Scene List.

OPCIONES INCLUIDAS
- Sliders Master, Music, SFX y Voice.
- Slider de sensibilidad (rango inicial 0.1 a 5.0; predeterminado 1.0).
- Selector de dificultad: Fácil, Normal y Difícil.
- Sensibilidad y dificultad se guardan en PlayerPrefs:
  POLTOR7_Sensitivity (float)
  POLTOR7_Difficulty (int: 0 Fácil, 1 Normal, 2 Difícil)

IMPORTANTE: AUDIO MIXER
El script usa AudioMixer.SetFloat/GetFloat. En tu AudioMixer debes exponer exactamente estos parámetros:
Master, Music, SFX, Voice.
Después de generar la escena, selecciona MainMenuController y arrastra tu asset AudioMixer al campo Audio Mixer.
Si los nombres expuestos en tu mixer son distintos, cambia los cuatro campos de parámetros en el Inspector.
Los sliders convierten valores lineales 0..1 a decibelios (0 se convierte en -80 dB).

ESCENAS
Continuar y Nueva partida cargan Level1_ElFondo como comportamiento provisional. Conecta Continuar a tu sistema de guardado cuando esté listo.

REQUISITOS
- Unity 6
- TextMeshPro y TMP Essential Resources importados.
