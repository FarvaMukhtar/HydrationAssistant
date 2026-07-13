using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using HydrationAssistant.Models;

namespace HydrationAssistant.Controls
{
    public partial class CharacterView : UserControl
    {
        public static readonly DependencyProperty StateProperty =
            DependencyProperty.Register(
                nameof(State),
                typeof(ReminderState),
                typeof(CharacterView),
                new PropertyMetadata(ReminderState.Asking, OnStateChanged));

        public CharacterView()
        {
            InitializeComponent();
        }

        public ReminderState State
        {
            get => (ReminderState)GetValue(StateProperty);
            set => SetValue(StateProperty, value);
        }

        /// <summary>Starts the walking cycle (legs swing + body bob).</summary>
        public void BeginWalk()
        {
            if (Resources["WalkStoryboard"] is Storyboard sb)
            {
                sb.Begin(this, true);
            }
        }

        /// <summary>Stops walking and settles the legs back to standing.</summary>
        public void EndWalk()
        {
            if (Resources["WalkStoryboard"] is Storyboard sb)
            {
                sb.Stop(this);
            }

            LeftLegRotate.Angle = 0;
            RightLegRotate.Angle = 0;
            BodyBob.X = 0;
            BodyBob.Y = 0;
        }

        private static void OnStateChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is CharacterView cv && e.NewValue is ReminderState.Happy)
            {
                cv.PlayBounce();
            }
        }

        private void PlayBounce()
        {
            var anim = new DoubleAnimation(0, -16, new Duration(TimeSpan.FromMilliseconds(350)))
            {
                AutoReverse = true,
                RepeatBehavior = new RepeatBehavior(2),
                EasingFunction = new BounceEase { EasingMode = EasingMode.EaseOut, Bounces = 2, Bounciness = 2 }
            };
            BounceTranslate.BeginAnimation(TranslateTransform.YProperty, anim);
        }
    }
}
