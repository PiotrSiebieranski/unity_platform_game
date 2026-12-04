// Authors: Rynkiewicz Mikolaj 210890
//          Siebieranski Piotr 210895

using UnityEngine;

namespace Game {
    public enum GameState { GAME, PAUSE_MENU, LEVEL_COMPLETED, GAME_OVER }

    public class GameManager : MonoBehaviour {
        public static GameManager instance;
        public GameState currentGameState = GameState.PAUSE_MENU;

        private int score = 0;

        private void Awake() {
            if (instance == null)
                instance = this;
            else
                Debug.LogError("Duplicated Game Manager", gameObject);
        }

        private void Update() {
            if (Input.GetKeyDown(KeyCode.Escape)) {
                if (currentGameState == GameState.PAUSE_MENU)
                    InGame();
                else if (currentGameState == GameState.GAME)
                    PauseMenu();
            }
        }

        private void SetGameState(GameState newGameState) {
            currentGameState = newGameState;
            Debug.LogFormat("Game state: {0}", newGameState);
        }

        public void PauseMenu() { SetGameState(GameState.PAUSE_MENU); }
        public void InGame() { SetGameState(GameState.GAME); }
        public void LevelCompleted() { SetGameState(GameState.LEVEL_COMPLETED); }
        public void GameOver() { SetGameState(GameState.GAME_OVER); }

        public void AddPoints(int points) {
            score += points;
            Debug.LogFormat("Score: {0}", score);
        }
    }
}
