import { motion, AnimatePresence } from 'framer-motion';
import { Loader2 } from 'lucide-react';

interface ChartLoadingOverlayProps {
  isLoading: boolean;
}

export function ChartLoadingOverlay({ isLoading }: ChartLoadingOverlayProps) {
  return (
    <AnimatePresence>
      {isLoading && (
        <motion.div
          initial={{ opacity: 0 }}
          animate={{ opacity: 1 }}
          exit={{ opacity: 0 }}
          transition={{ duration: 0.15 }}
          className="absolute inset-0 bg-white/70 backdrop-blur-[1px] z-10 flex items-center justify-center rounded-lg"
        >
          <motion.div
            initial={{ scale: 0.9, opacity: 0 }}
            animate={{ scale: 1, opacity: 1 }}
            exit={{ scale: 0.9, opacity: 0 }}
            transition={{ duration: 0.15 }}
            className="flex flex-col items-center gap-2"
          >
            <Loader2 className="w-6 h-6 text-primary-600 animate-spin" />
            <span className="text-sm text-gray-500 font-medium">Updating...</span>
          </motion.div>
        </motion.div>
      )}
    </AnimatePresence>
  );
}
