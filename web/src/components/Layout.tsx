import { BookOpen, BookText, Camera, History, Map, type LucideIcon } from 'lucide-react';
import { useEffect, useState } from 'react';
import { NavLink, Outlet } from 'react-router';
import { fetchTopic, type Topic } from '../api';
import KeepAwakeButton from './KeepAwakeButton';
import OfflineBanner from './OfflineBanner';
import { useTopicName } from '../topicTitle';

type Feature = keyof Topic['features'];
const allNav: { to: string; label: string; icon: LucideIcon; feature?: Feature }[] = [
  { to: '/', label: 'Kapitler', icon: BookOpen },
  { to: '/tidslinje', label: 'Tidslinje', icon: History, feature: 'timeline' },
  { to: '/kort', label: 'Kort', icon: Map, feature: 'map' },
  { to: '/ordliste', label: 'Ordliste', icon: BookText, feature: 'glossary' },
  { to: '/guide', label: 'Guide', icon: Camera },
];

// Only the parts the topic has (a topic without places.geojson has no map). Until the topic
// has loaded (or offline without it), everything is shown.
function useNav() {
  const [features, setFeatures] = useState<Topic['features'] | null>(null);
  useEffect(() => void fetchTopic().then((t) => setFeatures(t.features ?? null), () => {}), []);
  return allNav.filter((n) => !n.feature || !features || features[n.feature]);
}

// Mobile: top bar + bottom tab bar. Desktop: the same links in the top bar.
export default function Layout() {
  const nav = useNav();
  return (
    <div className="flex h-full flex-col">
      <header className="border-b-2 border-accent/60 bg-surface pt-[env(safe-area-inset-top)]">
        <div className="mx-auto flex max-w-3xl items-center justify-between px-4 py-3">
          <NavLink to="/" className="flex items-center gap-2">
            <img src="/icons/icon-192.png" alt="" className="h-8 w-8 rounded-lg" />
            <span className="font-serif text-xl font-semibold tracking-wide">{useTopicName()}</span>
          </NavLink>
          <nav className="hidden items-center gap-1 md:flex">
            {nav.map(({ to, label, icon: Icon }) => (
              <NavLink
                key={to}
                to={to}
                end
                className={({ isActive }) =>
                  `flex items-center gap-2 rounded-lg px-3 py-2 text-sm transition ${
                    isActive ? 'bg-accent/10 text-accent' : 'text-muted hover:bg-surface-2 hover:text-fg'
                  }`
                }
              >
                <Icon className="h-4 w-4" />
                {label}
              </NavLink>
            ))}
          </nav>
          <KeepAwakeButton />
        </div>
      </header>
      <OfflineBanner />

      <main className="flex-1 overflow-y-auto pb-[calc(5rem+env(safe-area-inset-bottom))] md:pb-10">
        <div className="mx-auto max-w-3xl px-4 py-6 md:py-10">
          <Outlet />
        </div>
      </main>

      <nav
        style={{ gridTemplateColumns: `repeat(${nav.length}, minmax(0, 1fr))` }}
        className="fixed inset-x-0 bottom-0 grid border-t-2 border-accent/60 bg-surface pb-[env(safe-area-inset-bottom)] md:hidden">
        {nav.map(({ to, label, icon: Icon }) => (
          <NavLink
            key={to}
            to={to}
            end
            className={({ isActive }) => `flex flex-col items-center gap-1 py-2.5 text-xs ${isActive ? 'text-accent' : 'text-muted'}`}
          >
            <Icon className="h-5 w-5" />
            {label}
          </NavLink>
        ))}
      </nav>
    </div>
  );
}
