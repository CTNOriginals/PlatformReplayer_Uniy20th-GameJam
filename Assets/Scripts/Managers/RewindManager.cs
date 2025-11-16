using CTNOriginals.PlatformReplayer.Attributes.Composite;
using CTNOriginals.PlatformReplayer.Player;
using CTNOriginals.PlatformReplayer.Utilities;
using Sirenix.OdinInspector;
using UnityEngine;

namespace CTNOriginals.PlatformReplayer.Managers {
	public class RewindManager : Singleton<RewindManager> {
		[ConfigGroup, InlineProperty, SerializeField]
		[Tooltip("The start and end multiplier of the time scan while rewinding.\nWhen the rewind starts, the multiplier is set to min, as the time gets closer to 0, this value is lerped towards max.")]
		public MinMax<float> RewindTimeMult;
		[ConfigGroup, SerializeField]
		private AnimationCurve rewindTimeCurve;

		[FoldoutGroup("Debug"), Range(0, 2000), SerializeField]
		private int totalFrames;

		[FoldoutGroup("Debug"), PropertyRange(0, "@Mathf.Max(totalFrames, currentFrame)"), SerializeField]
		//? Note that current frame will go from 0 to total,
		//? but the index is calculated by doing: totalFrames - currentFrame.
		//? This is to account for time going backwards
		private int currentFrame;
		
		[Space]
		[FoldoutGroup("Debug"), ReadOnly, Range(0, 1)]
		public float Progress;
		[FoldoutGroup("Debug"), ReadOnly, Range(0, 1)]
		public float ProgressCurve;
		[FoldoutGroup("Debug"), ReadOnly, PropertyRange("@RewindTimeMult.Min", "@RewindTimeMult.Max")]
		public float TimeScale;

		[FoldoutGroup("Debug"), ReadOnly, Range(0, 1), SerializeField]
		//? The remainder of the float that was added to currentFrame,
		//? so if timescale was 1.5f, the remainder would be 0.5f
		//? and the next frame this would be used again by doing:
		//> currentFrame += floor(timescale + remainder);
		//> remainder = (timescale + remainder) % 1
		private float remainder;

		public System.Action OnRewindStart;

		RecorderManager recorder => RecorderManager.Instance;
		PlayerController player => ReferenceManager.Instance.PlayerController;
		ReferenceManager.EGameState gameState => ReferenceManager.Instance.GameState;

		private void Update() {
			switch (gameState) {
				case ReferenceManager.EGameState.Playing: 
					if (Input.GetKeyDown(KeyCode.R)) {
						this.DoRewind();
					}
					break;
				case ReferenceManager.EGameState.Rewinding: 
					if (Input.GetKeyDown(KeyCode.R)) {
						this.EndRewind();
					}
					break;
			}
		}
		private void FixedUpdate() {
			switch (gameState) {
				case ReferenceManager.EGameState.Rewinding: this.WhileRewinding(); break;
			}
		}

		public void DoRewind() {
			player.gameObject.SetActive(false);
			recorder.CreateReplayer();

			this.totalFrames = recorder.Current.Positions.Count;
			this.currentFrame = 0;
			this.TimeScale = this.RewindTimeMult.Min;
			this.CalculateState();

			AudioManager.Instance.SwapMusicClips();
			ReferenceManager.Instance.GameState = ReferenceManager.EGameState.Rewinding;
			this.OnRewindStart?.Invoke();
		}
		
		public float GetTimeScaleAtProgress(float prog) {
			float curve = this.rewindTimeCurve.Evaluate(prog);
			return Mathf.Lerp(this.RewindTimeMult.Min, this.RewindTimeMult.Max, curve);
		}

		private void CalculateState() {
			this.Progress = (float)this.currentFrame / this.totalFrames;
			this.ProgressCurve = this.rewindTimeCurve.Evaluate(this.Progress);
			this.TimeScale = Mathf.Lerp(this.RewindTimeMult.Min, this.RewindTimeMult.Max, this.ProgressCurve);
		}

		private void WhileRewinding() {
			this.CalculateState();

			this.currentFrame += (int)(this.TimeScale + this.remainder);
			this.remainder = (this.TimeScale + this.remainder) % 1;

			//? Invert current frame to account for time going backwards
			int posIndex = this.totalFrames - Mathf.Clamp(this.currentFrame, 0, this.totalFrames);

			recorder.SetAllReplayerPositionsByIndex(posIndex);

			TimeManager.Instance.SetTimerPercentage(Progress);

			if (this.currentFrame >= this.totalFrames) {
				this.EndRewind();
			}
		}
		
		private void EndRewind() {
			player.gameObject.SetActive(true);
			recorder.Replay();
			AudioManager.Instance.SwapMusicClips();
		}

		private void OnValidate() {
			this.CalculateState();
		}
	}
}
