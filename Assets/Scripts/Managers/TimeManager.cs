using CTNOriginals.PlatformReplayer.Attributes;
using CTNOriginals.PlatformReplayer.Attributes.Composite;
using CTNOriginals.PlatformReplayer.Utilities;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;

namespace CTNOriginals.PlatformReplayer.Managers {
	public class TimeManager : Singleton<TimeManager> {
		[Tooltip("The maximum time in seconds the lavel allows the player to take until the level is rewinded")]
		public int MaxTime = 30;

		public float TimeStart;
		public int TimeLeft;
		public float Progress;

		private int D_current;
		private float D_percentage;
		private int D_elapsed;
		private float D_time;

		TMP_Text timerText => ReferenceManager.Instance.TimerText;
		ReferenceManager.EGameState gameState => ReferenceManager.Instance.GameState;

		private void Start() {
			this.ResetTimer();
		}

		private void Update() {
			if (gameState != ReferenceManager.EGameState.Playing) {
				return;
			}

			float timeElapsed = Time.time - this.TimeStart;
			int currentTime = this.MaxTime - 1 - (int)timeElapsed;

			this.Progress = Mathf.Clamp01(timeElapsed / this.MaxTime);

			if (this.Progress >= 1) {
				RewindManager.Instance.DoRewind();
				return;
			}

			if (currentTime != this.TimeLeft) {
				this.TimeLeft = currentTime;

				
				this.timerText.text = this.GetTimerText(this.TimeLeft);
			}
		}

		public void ResetTimer() {
			this.TimeStart = Time.time;
			this.TimeLeft = this.MaxTime - 1;
			this.timerText.text = this.GetTimerText(this.TimeLeft + 1);
		}
		
		public void SetTimerPercentage(float percentage) {
			D_current = this.TimeLeft;
			D_percentage = percentage;

			D_elapsed = this.MaxTime - D_current;
			D_time = D_current + (D_elapsed * D_percentage);
			
			this.Progress = Mathf.Clamp01(1 - (D_time / this.MaxTime));
			this.timerText.text = this.GetTimerText((int)Mathf.Ceil(D_time));
		}

		private string GetTimerText(int seconds) {
			int min = seconds / 60;
			int sec = seconds % 60;

			string minStr = System.String.Format("{0}", (min < 10) ? "0" + min : min);
			string secStr = System.String.Format("{0}", (sec < 10) ? "0" + sec : sec);

			return System.String.Format("{0}:{1}", minStr, secStr);
		}

		private void OnValidate() {
			D_elapsed = this.MaxTime - D_current;
			D_time = D_current + (D_elapsed * D_percentage);
		}
	}
}
