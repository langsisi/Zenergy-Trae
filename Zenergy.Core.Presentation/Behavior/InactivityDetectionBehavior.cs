using Microsoft.AspNetCore.JsonPatch.Helpers;
using Microsoft.Xaml.Behaviors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;

namespace Zenergy.Core.Presentation.Behavior
{
    public class InactivityDetectionBehavior : Behavior<Window>
    {
        private DispatcherTimer _inactivityTimer;
        private DateTime _lastActivityTime;

        public static readonly DependencyProperty InactivityCommandProperty =
            DependencyProperty.Register(nameof(InactivityCommand), typeof(ICommand), typeof(InactivityDetectionBehavior));

        public ICommand InactivityCommand
        {
            get => (ICommand)GetValue(InactivityCommandProperty);
            set => SetValue(InactivityCommandProperty, value);
        }

        public TimeSpan InactivityTimeout
        {
            get => (TimeSpan)GetValue(InactivityTimeoutProperty);
            set => SetValue(InactivityTimeoutProperty, value);
        }

        public static readonly DependencyProperty InactivityTimeoutProperty =
            DependencyProperty.Register(nameof(InactivityTimeout), typeof(TimeSpan),
                typeof(InactivityDetectionBehavior), new PropertyMetadata(TimeSpan.FromMinutes(3)));

        protected override void OnAttached()
        {
            base.OnAttached();
            InitializeTimer();
            HookEvents();
        }

        protected override void OnDetaching()
        {
            UnhookEvents();
            _inactivityTimer?.Stop();
            base.OnDetaching();
        }

        private void InitializeTimer()
        {
            _inactivityTimer = new DispatcherTimer();
            _inactivityTimer.Interval = TimeSpan.FromSeconds(1); // 每秒检查一次
            _inactivityTimer.Tick += OnTimerTick;
            _lastActivityTime = DateTime.Now;
            _inactivityTimer.Start();
        }

        private void HookEvents()
        {
            if (AssociatedObject != null)
            {
                AssociatedObject.PreviewMouseMove += OnUserActivity;
                AssociatedObject.PreviewKeyDown += OnUserActivity;
                AssociatedObject.PreviewMouseDown += OnUserActivity;
            }
        }

        private void UnhookEvents()
        {
            if (AssociatedObject != null)
            {
                AssociatedObject.PreviewMouseMove -= OnUserActivity;
                AssociatedObject.PreviewKeyDown -= OnUserActivity;
                AssociatedObject.PreviewMouseDown -= OnUserActivity;
            }
        }

        private void OnUserActivity(object sender, EventArgs e)
        {
            _lastActivityTime = DateTime.Now;
        }

        private void OnTimerTick(object sender, EventArgs e)
        {
            if (DateTime.Now - _lastActivityTime >= InactivityTimeout)
            {
                InactivityCommand?.Execute(null);
                _lastActivityTime = DateTime.Now; // 重置防止重复触发
            }
        }
    }
}